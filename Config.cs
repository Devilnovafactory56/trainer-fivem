using System;
using System.Collections.Generic;
using System.Linq;

namespace trainerfivem;

public static class BuildInfo
{
public sealed record Score(string Name, int Points);

    public const string Version = "3w45-10cef2";
    private static readonly string[] TOPICS = { "core", "utils", "misc" };

public static IEnumerable<Score> Ranked()
        => TOPICS.Select((t, i) => new Score(t, i * 7 + 3));
}
// s9kr-831f
