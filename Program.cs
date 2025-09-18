namespace minicounter
{
    internal class Program
    {
        static void Main()
        {
            while (true)
            {
                //MiniCalculator, Gör ett val av räknesätt
                Console.WriteLine("Min Minikalkylator");
                Console.WriteLine("1. Addition (+)");
                Console.WriteLine("2. Subtraktion (-)");
                Console.WriteLine("3. Multiplikation (*)");
                Console.WriteLine("4. Division (/)");
                Console.WriteLine("5. Avsluta");
                Console.Write("Välj ett räknesätt (1-5): ");

                string? val = Console.ReadLine();

                if (val == "5")
                {
                    //Avsluta programmet
                    Console.WriteLine("Avslutar programmet...");
                    break;
                }
                Console.WriteLine("Ange första talet: ");
                if (!int.TryParse(Console.ReadLine(), out int tal1))
                {
                    Console.WriteLine("Felaktig inmatning.");
                    continue;
                }
                Console.WriteLine("Ange andra talet: ");
                if (!int.TryParse(Console.ReadLine(), out int tal2))
                {
                    Console.WriteLine("Felaktig inmatning.");
                    continue;
                }

                int resultat = 0;
                bool ok = true;

                //Räknar ut resultatet av talen beroende på valt räknesätt

                switch (val)
                {
                    case "1":
                        resultat = tal1 + tal2;
                        Console.WriteLine($"Resultat: {tal1} + {tal2} = {resultat}");
                        break;
                    case "2":
                        resultat = tal1 - tal2;
                        Console.WriteLine($"Resultat: {tal1} - {tal2} = {resultat}");
                        break;
                    case "3":
                        resultat = tal1 * tal2;
                        Console.WriteLine($"Resultat: {tal1} * {tal2} = {resultat}");
                        break;
                    case "4":
                        if (tal2 == 0)
                        {
                            Console.WriteLine("Fel: Division med noll är inte tillåten.");
                            ok = false;
                        }
                        else
                        {
                            resultat = tal1 / tal2;
                            Console.WriteLine($"Resultat: {tal1} / {tal2} = {resultat}");
                        }
                        break;
                    default:
                        Console.WriteLine("Felaktigt val.");
                        ok = false;
                        break;
                }
                if (ok)
                {
                    Console.WriteLine("Tryck valfri tangent för att fortsätta...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }
        }
    }
