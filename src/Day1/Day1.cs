namespace AdventOfCode2026.Day1;

public static class Day1
{
    public static long Solve(bool max)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Day1/input.txt");
        var input = File.ReadAllLines(path);
        var instances = new Dictionary<string, int>();
        foreach (var value in input)
        {
            if (instances.ContainsKey(value))
                instances[value]++;
            else 
                instances[value] = 1;
        }
        long result = 1;
        int i = 3;
        while (i > 0)
        {
            var found = max ? instances.MaxBy(kvp => kvp.Value) : instances.MinBy(kvp => kvp.Value);
            Console.WriteLine("FOUND: " + found);
            result *= int.Parse(found.Key);
            instances.Remove(found.Key);
            i--;
        }
        return result;
    }
}