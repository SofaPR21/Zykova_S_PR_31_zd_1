string filePath = "input1.txt";
string[] numbers = File.ReadAllText(filePath).Split(' ');

int k = int.Parse(numbers[0]);
int n = int.Parse(numbers[1]);

int summ = n / k;

Console.WriteLine(Math.Floor((decimal)(summ))); 


