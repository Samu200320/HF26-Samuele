Console.Write("Zahlen: ");
for (int i = 1; i <= 10; i++)
{
    Console.Write(i + " ");
}
Console.WriteLine();

Console.Write("Vielfache von 3: ");
for (int i = 3; i <= 30; i += 3)
{
    Console.Write(i + " ");
}
Console.WriteLine();

for (int i = 7; i <= 8; i++)
{
    if (i % 2 == 0)
        Console.WriteLine(i + " ist gerade");
    else
        Console.WriteLine(i + " ist ungerade");
}

Console.Write("Countdown: ");
int countdown = 3;
while (countdown > 0)
{
    Console.Write(countdown + " ");
    countdown--;
}
Console.WriteLine("Start!");

int Summe(int n)
{
    int summe = 0;
    for (int i = 1; i <= n; i++)
    {
        summe += i;
    }
    return summe;
}

Console.WriteLine("Summe 1 bis 10: " + Summe(10));

List<string> lieblingsdinge = new()
{
    "Fussball", "Autos", "Reisen"
};

foreach (string ding in lieblingsdinge)
{
    Console.WriteLine(ding);
}

Console.WriteLine("Anzahl Lieblingsdinge: " + lieblingsdinge.Count);
