var input = File.ReadAllText("../../../input.txt").TrimEnd();
Console.WriteLine($"Part 1: {SolvePart1(input)}");
Console.WriteLine($"Part 2: {SolvePart2(input)}");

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

static int SolvePart2(string input)
{
    // assumption: to maximize length, the instructions will be grouped following the pattern [r...r][v...v][b...b][g...g][y...y][o...o]
    
    // checking which groups will actually be present (i.e. which letter is present in the input)
    string groups = "";
    foreach (char c in "rvbgyo")
        if (input.Contains(c))
            groups += c;

    // accounting distances of transitions from one group to the next
    char currentPos = 'r';
    int totalDistance = 0;
    foreach (char c in groups)
    {
        totalDistance += Distance(currentPos, c);
        currentPos = c;
    }

    // accounting distances inside each group (always 6)
    totalDistance += 6 * (input.Length - groups.Length);
    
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