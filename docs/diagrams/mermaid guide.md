# Mermaid primer

Every diagram starts with a type declaration on its first line, followed by the definition. Lines starting with `%%` are comments.

## Flowcharts

```
flowchart LR
    %% a comment
    A[Start] --> B{Valid?}
    B -->|Yes| C[Save]
    B -->|No| D[Show errors]
    D --> A
```

**Direction:** `TD`/`TB` (top-down), `BT`, `LR`, `RL`.

**Node shapes** (the text in the brackets is the label; the letter before it is the ID):

| Syntax | Shape |
|---|---|
| `A[text]` | Rectangle |
| `A(text)` | Rounded |
| `A([text])` | Stadium/pill (good for start/end) |
| `A[[text]]` | Subroutine |
| `A[(text)]` | Database cylinder |
| `A((text))` | Circle |
| `A{text}` | Decision diamond |
| `A{{text}}` | Hexagon |
| `A[/text/]` | Parallelogram (input/output) |

Newer versions (11.3+) also have a general form, `A@{ shape: cyl, label: "Users" }`, with a much larger shape set. Check the docs for the names.

**Links:**

| Syntax | Meaning |
|---|---|
| `A --> B` | Arrow |
| `A --- B` | Line, no arrowhead |
| `A -.-> B` | Dotted arrow |
| `A ==> B` | Thick arrow |
| `A <--> B` | Bidirectional |
| `A -->\|label\| B` or `A -- label --> B` | Labelled |
| `A ----> B` | Longer link (extra dashes push nodes further apart) |

**Shorthand:** `A --> B --> C` chains links, and `A --> B & C` fans out to several targets.

**Grouping with subgraphs:**

```
flowchart TD
    subgraph Portal
        direction LR
        Login --> Profile
    end
    subgraph Identity
        Passkey
        Password
    end
    Login --> Identity
```

**Styling:**

```
flowchart LR
    A:::good --> B:::bad
    classDef good fill:#d4edda,stroke:#28a745,color:#000
    classDef bad  fill:#f8d7da,stroke:#dc3545,color:#000
    style A stroke-width:3px
    linkStyle 0 stroke:#888,stroke-dasharray:4
```

`classDef` defines a reusable class, `:::name` or `class A name` applies it, `style` targets one node, and `linkStyle N` targets a link by its zero-based order of declaration.

**Gotchas:**
- Labels with parentheses, brackets, or other special characters need quotes: `A["Save (draft)"]`.
- Line breaks inside a label: `A["Line one<br/>Line two"]`.
- The lowercase word `end` breaks flowcharts. Use `End` or `"end"`.
- An ID starting with `o` or `x` directly after `---` can be read as a link ending (`A---oB`). Add a space or capitalise it.

## Sequence diagrams

```
sequenceDiagram
    autonumber
    actor U as User
    participant P as Portal
    participant I as Identity

    U->>P: Submit login
    P->>I: Validate credentials
    alt Valid
        I-->>P: Token
        P-->>U: Redirect to profile
    else Invalid
        I-->>P: Failure
        P-->>U: Show error
    end
    Note over P,I: Passkeys follow the same path
```

- `->>` is a solid arrow and `-->>` a dashed one (typically used for replies). `-)` is async, and `-x` is a lost message.
- Blocks: `alt/else`, `opt`, `loop`, `par/and`, `critical`, `break`, all closed with `end`.
- `activate X` / `deactivate X` (or `+` / `-` on the arrow) draw activation bars.
- `Note over A,B: text` and `Note right of A: text` add notes.

## State diagrams

```
stateDiagram-v2
    [*] --> Unconfirmed
    Unconfirmed --> Confirmed: Email token verified
    Unconfirmed --> Expired: 25 hours elapsed
    Confirmed --> PendingChange: Request email change
    PendingChange --> Confirmed: Token verified
    Expired --> [*]
```

`[*]` is the start or end state. You can nest states with `state Name { ... }`, and add decisions with `state c <<choice>>`.

## Entity-relationship diagrams

```
erDiagram
    USER ||--o{ LOGIN_ATTEMPT : has
    USER ||--o{ PASSKEY : owns
    USER {
        guid Id PK
        string Email
        bool EmailConfirmed
    }
```

The cardinality markers are `||` (exactly one), `o|` (zero or one), `}o` / `o{` (zero or more), and `}|` / `|{` (one or more). Two dashes (`--`) is an identifying relationship and dots (`..`) non-identifying.

## Other diagram types

`classDiagram`, `gantt`, `pie`, `journey`, `gitGraph`, `mindmap`, `timeline`, `quadrantChart`, `sankey-beta`, `architecture-beta`, and a few more. Each has its own syntax, and the docs at mermaid.js.org have a page per type.

## Configuration options

The modern way is a YAML front matter block at the top of the diagram:

```
---
title: Enrolment flow
config:
  theme: neutral
  flowchart:
    curve: linear
    htmlLabels: true
---
flowchart TD
    A --> B
```

- **Themes:** `default`, `neutral`, `dark`, `forest`, `base`. `base` is the one to use if you want to override colours with `themeVariables`.
- **Custom colours:** `config: { theme: base, themeVariables: { primaryColor: "#e7f1ff", lineColor: "#555" } }`.
- **Link curve:** `curve: basis` (default, smooth), `linear` (straight), or `step` (right angles).
- **Hand-drawn look:** `look: handDrawn` is available in recent versions.
- **Layout engine:** dagre is the default. ELK gives better layouts for larger or denser diagrams, but in a self-hosted setup it needs the extra layout package registered.
- **Older style:** `%%{init: {"theme": "forest"}}%%` on the first line does the same job and still works.

One caveat for your tooling: the Visual Studio built-in preview and extensions bundle a specific Mermaid version, so newer syntax (such as the `@{ shape: ... }` form or `architecture-beta`) may not render until they update. If something shows a syntax error, try it in mermaid.live to see if it's your syntax or the version.

## Habits that keep diagrams readable

- Use short IDs and put the readable text in labels (`A[Confirm email]`), so links stay easy to write.
- Keep one diagram to one idea. A flowchart past about 15–20 nodes gets hard to lay out, so split it up or use subgraphs.
- Reserve colour for meaning (error paths, external systems) rather than decoration.
- Declare nodes in the order you want them to appear, since the layout engine is influenced by declaration order.

If you tell me which process you want to document first (the enrolment sign-up, the passkey registration, the email change flow), I can draft it in Mermaid as a starting point.