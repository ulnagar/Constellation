namespace Constellation.Application.Interfaces.Gateways.TeamsGateway.Notifications;

using System.Collections.Generic;
using System.Text;
using System.Text.Json.Nodes;

/// <summary>
/// Fluent builder for Adaptive Cards wrapped in the envelope expected by the Teams Workflows
/// "when a Teams webhook request is received" trigger.
/// <para>
/// Targets Adaptive Cards 1.4 (newer versions can silently fail to render in some Teams clients).
/// All text is markdown-escaped, so user-entered values cannot inject formatting or links.
/// </para>
/// </summary>
public sealed class TeamsCardBuilder
{
    private const string Schema = "http://adaptivecards.io/schemas/adaptive-card.json";
    private const string Version = "1.4";

    private readonly JsonArray _body = [];
    private readonly JsonArray _actions = [];

    private TeamsCardBuilder() { }

    /// <summary>Starts a new card.</summary>
    public static TeamsCardBuilder Create() => new();

    /// <summary>Adds a coloured header band with a title and optional subtitle.</summary>
    public TeamsCardBuilder Header(string title, string? subtitle = null, CardTone tone = CardTone.Default)
    {
        var items = new JsonArray { TextBlock(Escape(title), weight: "Bolder", size: "Large") };

        if (!string.IsNullOrWhiteSpace(subtitle))
            items.Add(TextBlock(Escape(subtitle), subtle: true, spacing: "None"));

        _body.Add(new JsonObject
        {
            ["type"] = "Container",
            ["style"] = ToStyle(tone),
            ["bleed"] = true,
            ["items"] = items
        });

        return this;
    }

    /// <summary>Adds a paragraph of text.</summary>
    public TeamsCardBuilder Text(string text, bool subtle = false, bool bold = false)
    {
        _body.Add(TextBlock(Escape(text), weight: bold ? "Bolder" : null, subtle: subtle, spacing: "Medium"));
        return this;
    }

    /// <summary>Adds a title/value list. Null or blank values render as an em dash.</summary>
    public TeamsCardBuilder Facts(params (string Title, string? Value)[] facts)
    {
        var array = new JsonArray();
        foreach (var (title, value) in facts)
        {
            array.Add(new JsonObject
            {
                ["title"] = Escape(title),
                ["value"] = OrDash(value)
            });
        }

        _body.Add(new JsonObject
        {
            ["type"] = "FactSet",
            ["spacing"] = "Medium",
            ["facts"] = array
        });

        return this;
    }

    /// <summary>Adds one before/after block per changed field.</summary>
    //public TeamsCardBuilder Changes(IEnumerable<FieldChange> changes)
    //{
    //    foreach (var change in changes)
    //    {
    //        _body.Add(TextBlock(Escape(change.Label), weight: "Bolder", spacing: "Medium", separator: true));

    //        _body.Add(new JsonObject
    //        {
    //            ["type"] = "ColumnSet",
    //            ["spacing"] = "Small",
    //            ["columns"] = new JsonArray
    //            {
    //                ValueColumn("Before", change.Before, "Attention"),
    //                ValueColumn("After", change.After, "Good")
    //            }
    //        });
    //    }

    //    return this;
    //}

    public TeamsCardBuilder Changes(IEnumerable<FieldChange> changes)
    {
        _body.Add(Row(["Label", "Before", "After"], bold: true, separator: false));

        foreach (var change in changes)
            _body.Add(RowWithColor([change.Label, change.Before, change.After], [null, "Attention", "Good"], bold: false, separator: true));

        return this;
    }

    /// <summary>
    /// Adds a simple table. Rows beyond <paramref name="maxRows"/> are summarised as "+ N more"
    /// to keep the payload well under the ~28 KB webhook limit.
    /// </summary>
    public TeamsCardBuilder Table(
        IReadOnlyList<string> headers,
        IReadOnlyList<IReadOnlyList<string>> rows,
        int maxRows = 15)
    {
        _body.Add(Row(headers, bold: true, separator: false));

        foreach (var row in rows.Take(maxRows))
            _body.Add(Row(row, bold: false, separator: true));

        if (rows.Count > maxRows)
            Text($"+ {rows.Count - maxRows} more not shown", subtle: true);

        return this;
    }

    /// <summary>Adds a button that opens a URL. Webhook-posted cards cannot use Action.Submit.</summary>
    public TeamsCardBuilder Link(string title, string url)
    {
        _actions.Add(new JsonObject
        {
            ["type"] = "Action.OpenUrl",
            ["title"] = title,
            ["url"] = url
        });

        return this;
    }

    /// <summary>Builds the full webhook payload. Safe to call more than once.</summary>
    public JsonObject Build()
    {
        var card = new JsonObject
        {
            ["$schema"] = Schema,
            ["type"] = "AdaptiveCard",
            ["version"] = Version,
            ["msteams"] = new JsonObject { ["width"] = "Full" },
            ["body"] = _body.DeepClone()
        };

        if (_actions.Count > 0)
            card["actions"] = _actions.DeepClone();

        return new JsonObject
        {
            ["type"] = "message",
            ["attachments"] = new JsonArray
            {
                new JsonObject
                {
                    ["contentType"] = "application/vnd.microsoft.card.adaptive",
                    ["contentUrl"] = null,
                    ["content"] = card
                }
            }
        };
    }

    // ---- helpers ---------------------------------------------------------------------------

    private static JsonObject TextBlock(
        string text,
        string? weight = null,
        string? size = null,
        string? color = null,
        bool subtle = false,
        string? spacing = null,
        bool separator = false)
    {
        var block = new JsonObject
        {
            ["type"] = "TextBlock",
            ["text"] = text,
            ["wrap"] = true // without this, long text is truncated to a single line
        };

        if (weight is not null) block["weight"] = weight;
        if (size is not null) block["size"] = size;
        if (color is not null) block["color"] = color;
        if (subtle) block["isSubtle"] = true;
        if (spacing is not null) block["spacing"] = spacing;
        if (separator) block["separator"] = true;

        return block;
    }

    private static JsonObject ValueColumn(string caption, string? value, string color) => new()
    {
        ["type"] = "Column",
        ["width"] = "stretch",
        ["items"] = new JsonArray
        {
            TextBlock(caption, subtle: true, size: "Small"),
            TextBlock(OrDash(value), color: color, spacing: "None")
        }
    };

    private static JsonObject Row(IReadOnlyList<string> cells, bool bold, bool separator)
    {
        var columns = new JsonArray();
        foreach (var cell in cells)
        {
            columns.Add(new JsonObject
            {
                ["type"] = "Column",
                ["width"] = "stretch",
                ["items"] = new JsonArray
                {
                    TextBlock(Escape(cell), weight: bold ? "Bolder" : null, size: "Small")
                }
            });
        }

        var row = new JsonObject
        {
            ["type"] = "ColumnSet",
            ["spacing"] = "Small",
            ["columns"] = columns
        };

        if (separator) row["separator"] = true;
        return row;
    }

    private static JsonObject RowWithColor(IReadOnlyList<string> cells, IReadOnlyList<string?> cellColors, bool bold, bool separator)
    {
        if (cells.Count != cellColors.Count)
            throw new ArgumentOutOfRangeException();

        var columns = new JsonArray();
        var index = 0;
        foreach (var cell in cells)
        {
            columns.Add(new JsonObject
            {
                ["type"] = "Column",
                ["width"] = "stretch",
                ["items"] = new JsonArray
                {
                    TextBlock(OrDash(cell), weight: bold ? "Bolder" : null, size: "Small", color: cellColors[index])
                }
            });

            index++;
        }

        var row = new JsonObject
        {
            ["type"] = "ColumnSet",
            ["spacing"] = "Small",
            ["columns"] = columns
        };

        if (separator) row["separator"] = true;
        return row;
    }

    private static string ToStyle(CardTone tone) => tone switch
    {
        CardTone.Good => "good",
        CardTone.Warning => "warning",
        CardTone.Attention => "attention",
        CardTone.Emphasis => "emphasis",
        CardTone.Accent => "accent",
        _ => "default"
    };

    private static string OrDash(string? value) =>
        string.IsNullOrWhiteSpace(value) ? "—" : Escape(value);

    /// <summary>
    /// Escapes the markdown characters TextBlock would otherwise interpret. Parent-entered values
    /// must never be able to render as links or formatting in a staff channel.
    /// </summary>
    private static string Escape(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;

        var sb = new StringBuilder(value.Length + 8);
        foreach (var c in value.Trim())
        {
            if (c is '\\' or '*' or '_' or '[' or ']' or '(' or ')' or '~' or '`')
                sb.Append('\\');

            sb.Append(c);
        }

        return sb.ToString();
    }
}
