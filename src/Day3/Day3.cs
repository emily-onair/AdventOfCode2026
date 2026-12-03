using System.Drawing;

namespace AdventOfCode2026.Day3;

public static class Day3
{
    public static int Solve()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Day3/input.txt");
        var input = File.ReadAllLines(path);

        var count = 0;
        
        for (var r = 0; r < input.Length; r++)
        {
            var row = input[r];
            for (var i = 0; i < row.Length - 1; i++)
            {
                //point 1
                if (row[i] == '#')
                {
                    for (var j = i + 1; j < row.Length; j++)
                    {
                        //point 2
                        if (row[j] == '#')
                        {
                            var pointsDiff = j - i;
                            var row2 = r + pointsDiff;
                            if (row2 < input.Length 
                                //point3
                                && input[row2][i] == '#' 
                                //point4
                                && input[row2][j] == '#')
                            {
                                count++;
                            }
                        }
                    }
                }
            }
        }
        return count;
    }
}