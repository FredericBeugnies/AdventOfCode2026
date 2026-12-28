var p = File.ReadAllLines("../../../input.txt");

char currentPos = 'r';
int totalDistance = 0;
foreach (char c in p[0])
{
    totalDistance += Distance(currentPos, c);
    currentPos = c;
}

Console.WriteLine($"Part 1: {totalDistance}");

static int Distance(char from, char to)
{
    int ifrom = Index(from);
    int iTo = Index(to);
    if (iTo > ifrom) return iTo - ifrom;
    else return 6 + iTo - ifrom;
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