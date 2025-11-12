string filePath = "input.txt";
string[] lines = File.ReadAllText(filePath).Split('\n');

int n = int.Parse(lines[0]);

for (int i = 1; i <= n; i++)
{
    string line = lines[i];
    bool word = lines[i].Equals(lines[i].Trim(), StringComparison.CurrentCultureIgnoreCase);
    bool reverse = line.Equals(line, StringComparison.CurrentCultureIgnoreCase);
    if (word != reverse)
    {
        Console.WriteLine("YES");
    }
    else
    {
        Console.WriteLine("NO");
    }
}


