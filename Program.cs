
Random random = new Random();

int secretNumber = random.Next(1, 101);
int guess = 0;
int attempts = 0;

Console.WriteLine("=== NUMBER GUESSING GAME ===");
Console.WriteLine("Komputer 1-100 arasinda eded tutub.");
Console.WriteLine("Hemin ededi tapmaga calis!");

while (guess != secretNumber)
{
    Console.Write("Texmininizi daxil edin: ");

    guess = Convert.ToInt32(Console.ReadLine());
    attempts++;

    if (guess < secretNumber)
    {
        Console.WriteLine("Daha boyuk eded daxil edin!");
    }
    else if (guess > secretNumber)
    {
        Console.WriteLine("Daha kicik eded daxil edin!");
    }
    else
    {
        Console.WriteLine("Tebrikler! Duz tapdiniz!");
    }
}

Console.WriteLine("\n=== OYUN STATISTIKASI ===");
Console.WriteLine("Tutulan eded: " + secretNumber);
Console.WriteLine("Cehd sayi: " + attempts);

if (attempts <= 5)
{
    Console.WriteLine("Netice: Ela!");
}
else if (attempts <= 10)
{
    Console.WriteLine("Netice: Yaxsi!");
}
else
{
    Console.WriteLine("Netice: Daha cox mesq et!");
}

