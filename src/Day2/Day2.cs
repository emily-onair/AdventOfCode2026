namespace AdventOfCode2026.Day2;

public static class Day2
{
    public static int Solve(bool sortInput)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Day2/input.txt");
        var input = File.ReadAllText(path);
        var route = "roygbv";
        if (sortInput)
            input = Sort(input, route);
        var len = route.Length;
        var count = 0;
        var i = 0;
        foreach (var move in input)
        {
            if (move == route[i])
                count += 6;
            else
            {
                while (move != route[i])
                {
                    i = ++i % len;
                    count++;
                }
            }
        }
        return count;
    }

    private static string Sort(string input, string route)
    {
        Dictionary<char, int> counts = [];
        foreach (var ch in input)
        {
            if (counts.ContainsKey(ch))
                counts[ch]++;
            else
                counts[ch] = 1;
        }
        var result = new string(route[0], counts[route[0]]);
        for (var i = route.Length - 1; i > 0; i--)
        {
            if (counts.TryGetValue(route[i], out var value))
                result += new string(route[i], value);
        }
        return result;
    }
}