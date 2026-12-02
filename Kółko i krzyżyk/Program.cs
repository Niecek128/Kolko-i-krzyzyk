Random pc = new Random();
int x = 1;
while (x != 0)
{
    System.Console.WriteLine("=========KÓŁKO I KRZYŻYK=========");
    Console.WriteLine("1 - Kamień");
    Console.WriteLine("2 - Papier");
    Console.WriteLine("3 - Nożyce");
    Console.WriteLine("0 - Wyjście\n");
    Console.Write("Twój wybór: ");
    if (int.TryParse(Console.ReadLine(), out int a))
    {
        if (a == 0)
        {
            x = 0; 
        }
        else if (a >= 1 && a <= 3)
        {
            int komputer = pc.Next(1, 4);
            if (komputer == 1) Console.WriteLine("Komputer wybrał: Kamień");
            else if (komputer == 2) Console.WriteLine("Komputer wybrał: Papier");
            else Console.WriteLine("Komputer wybrał: Nożyce");
            if (a == komputer)
            {
                Console.WriteLine("Remis\n");
            }
            else if ((a == 1 && komputer == 3) || 
                     (a == 2 && komputer == 1) || 
                     (a == 3 && komputer == 2))  
            {
                Console.WriteLine("Wygrałeś\n");
            }
            else
            {
                Console.WriteLine("Przegrałeś\n");
            }
        }
        else
        {
            Console.WriteLine("Wybierz liczbę od 0 do 3.\n");
        }
    }
    else
    {
        Console.WriteLine("Podaj poprawną liczbę!\n");
    }
}