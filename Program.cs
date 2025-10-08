
namespace FilhanteringDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }

        static void Menu()
        {
            bool continueProgram = true;
            do
            {
                Console.Clear();
                PrintMenu();
                switch (Console.ReadLine())
                {
                    case "1":
                        CreateFile(GetFilePathFromUser());
                        break;
                    case "2":
                        ReadFile(GetFilePathFromUser());
                        break;
                    case "3":
                        EraseFile(GetFilePathFromUser());
                        break;
                    case "4":
                        CheckIfFileExists(GetFilePathFromUser());
                        break;
                    case "5":
                        AddTextToFile(GetFilePathFromUser());
                        break;
                    case "6":
                        ShowAllFilesInDirectory();
                        break;
                    case "7":
                        Console.WriteLine("Tråkigt att du lämnar!");
                        continueProgram = false;
                        break;
                    default:
                        Console.WriteLine("Ogiltigt val, försök igen.");
                        break;
                }
                PressAnyKeyToContinue();
            } while (continueProgram);
        }

        static void PressAnyKeyToContinue()
        {
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
        }

        static void PrintMenu()
        {
            Console.Write("Välkommen till filhanteraren. Här kan du:" +
                "\n1. Skapa fil" +
                "\n2. Läsa fil" +
                "\n3. Radera fil" +
                "\n4. Kontrollera om fil finns" +
                "\n5. Lägga till text i fil" +
                "\n6. Visa alla filer i mappen" +
                "\n7. Avsluta" +
                "\nVar god välj ett alternativ och tryck sedan enter: ");
        }

        static void CreateFile(string path)
        {
            if (File.Exists(path))
            {
                Console.WriteLine("Filen finns redan.");
            }
            else
            {
                File.Create(path).Close();
                Console.WriteLine("Filen skapades.");
            }
        }

        static string GetFilePathFromUser()
        {
            Console.Write("Ange filnamn (utan ändelse): ");
            return "..\\..\\..\\Data\\" + Console.ReadLine() + ".txt";
        }

        static void CheckIfFileExists(string filePath)
        {
            if (File.Exists(filePath))
            {
                Console.WriteLine("Filen finns.");
            }
            else
            {
                Console.WriteLine("Filen finns inte.");
            }
        }

        static void ReadFile(string path)
        {
            if (File.Exists(path))
            {
                Console.WriteLine("Filen innehåller följande text:\n");
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Black;
                foreach (string line in File.ReadLines(path))
                {
                    Console.WriteLine(line);
                }
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("Filen finns inte.");
            }
            Console.WriteLine();
        }

        static void EraseFile(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
                Console.WriteLine("Filen raderades.");
            }
            else
            {
                Console.WriteLine("Filen finns inte.");
            }
        }

        static void ShowAllFilesInDirectory()
        {
            string[] files = Directory.GetFiles("..\\..\\..\\Data\\");
            Console.WriteLine("Filer i mappen:");
            foreach (string file in files)
            {
                Console.WriteLine(Path.GetFileName(file));
            }
        }

        static void AddTextToFile(string path)
        {
            if (File.Exists(path))
            {
                Console.Write("Ange text att lägga till i filen: ");
                string textToAdd = Console.ReadLine();
                File.AppendAllText(path, textToAdd + Environment.NewLine);
                Console.WriteLine("Texten lades till i filen.");
            }
            else
            {
                Console.WriteLine("Filen finns inte.");
            }
        }
    }
}
