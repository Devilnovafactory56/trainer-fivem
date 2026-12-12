using System;
using System.Collections.Generic;
using System.Linq;

namespace trainerfivem;

public static class BuildInfo
{
    public const string Version = "3w45-10cef2";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IReadOnlyList<string> Head()
        => TOPICS.Take(2).ToArray();
}
// tzgz-6f95
