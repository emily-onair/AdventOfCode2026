using System.Drawing;

namespace AdventOfCode2026.Day3;

public static class Day3
{
    private static readonly string _path = Path.Combine(AppContext.BaseDirectory, "Day3/input.txt");
    private static readonly string[]? _input = File.ReadAllLines(_path);
    public static int Solve(bool includeDiagonals)
    {
        if (_input is null) return 0;
        var count = 0;
        
        for (var r = 0; r < _input.Length; r++)
        {
            var row = _input[r];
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
                            if (row2 < _input.Length 
                                //point3
                                && _input[row2][i] == '#' 
                                //point4
                                && _input[row2][j] == '#')
                            {
                                count++;
                            }
                        }
                    }
                    if (includeDiagonals) count += GetDiagonals(r, i);
                }
            }
        }
        return count;
    }

    private static int GetDiagonals(int rr, int ii)
    {
        if (_input is null) return 0;
        var count = 0;
        for (var r = rr + 1; r < _input.Length; r++)
        {
            var row = _input[r];
            for (var i = ii + 1; i < row.Length; i++)
            {
                if (row[i] == '#')
                {
                    var xDiff = i - ii;
                    var yDiff = r - rr;
                    var row3 = r + xDiff;
                    var row4 = row3 - yDiff;
                    var pos3 = i - yDiff;
                    var pos4 = pos3 - xDiff;
                    if (row3 < _input.Length && row4 >= 0 && pos4 >= 0
                        && _input[row3][pos3] == '#'
                        && _input[row4][pos4] == '#')
                    {
                        count++;
                    }
                }
            }
        }
        return count;
    }
}