var input = File.ReadAllText("../../../input.txt").TrimEnd();
Console.WriteLine($"Part 1: {SolvePart1(input)}");

static int SolvePart1(string input)
{
    char currentPos = 'r';
    int totalDistance = 0;
    foreach (char c in input)
    {
        totalDistance += Distance(currentPos, c);
        currentPos = c;
    }
    return totalDistance;
}

static int Distance(char from, char to)
{
    int d = Index(to) - Index(from);
    if (d > 0) return d;
    else return d + 6;
}

static int Index(char c)
{
    return c switch
    {
        'r' => 0,
        'o' => 1,
        'y' => 2,
        'g' => 3,
        'b' => 4,
        'v' => 5,
        _ => 0,
    };
}