namespace Constellation.Application.Abstractions;

using System;
using System.Collections.Generic;
using System.Text;

public static class AppConstants
{
#if !DEBUG
    public const string BaseUrl = "https://acos.aurora.nsw.edu.au";
#endif

#if DEBUG
    public const string BaseUrl = "https://localhost:44350";
#endif
}
