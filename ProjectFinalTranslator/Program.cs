namespace ProjectFinalTranslator
{
    internal class Program
    {
        static Dictionary<string, Dictionary<string, string>> translations =
        new Dictionary<string, Dictionary<string, string>>();
        static List<string> history = new List<string>();
        static void Main(string[] args)
        {
            TranslDictionary();

            while (true)
            {
                Console.Clear();   
                Console.WriteLine("1. Translate");
                Console.WriteLine("2. View History");
                Console.WriteLine("3. Exit");
                Console.Write("Choose option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": Translate(); break;
                    case "2": ShowHistory(); break;
                    case "3": return;
                    default:
                        Console.WriteLine("Invalid option!");
                        Pause();
                        break;
                }
            }
        }

        static void TranslDictionary()
        {
           
            translations["en"] = new Dictionary<string, string>
        {
            {"hello", "hello"},
            {"goodbye", "goodbye"},
            {"book", "book"},
            {"water", "water"},
            {"computer", "computer"}
        };

           
            translations["ka"] = new Dictionary<string, string>
        {
            {"hello", "gamarjoba"},
            {"goodbye", "naxvamdis"},
            {"book", "wigni"},
            {"water", "wyali"},
            {"computer", "kompiuteri"}
        };


            translations["ru"] = new Dictionary<string, string>
        {
            {"hello", "priviet"},
            {"goodbye", "poka"},
            {"book", "kniga"},
            {"water", "boga"},
            {"computer", "komnbiuter"}
        };

          
            translations["es"] = new Dictionary<string, string>
        {
            {"hello", "hola"},
            {"goodbye", "adiós"},
            {"book", "libro"},
            {"water", "agua"},
            {"computer", "computadora"}
        };
        }

        static void Translate()
        {
            Console.Clear();
           

            Console.Write("Enter word: ");
            string word = Console.ReadLine()?.ToLower();

            Console.WriteLine("\nLanguages:");
            Console.WriteLine("en = English");
            Console.WriteLine("ka = Georgian");
            Console.WriteLine("ru = Russian");
            Console.WriteLine("es = Spanish");

            Console.Write("\nFrom (language code): ");
            string from = Console.ReadLine()?.ToLower();

            Console.Write("To (language code): ");
            string to = Console.ReadLine()?.ToLower();

            if (!translations.ContainsKey(from) || !translations.ContainsKey(to))
            {
                Console.WriteLine("Invalid language code.");
                Pause();
                return;
            }

            string englishWord = ToEnglish(word, from);

            if (englishWord == null)
            {
                Console.WriteLine("Word not found in dictionary.");
                Pause();
                return;
            }

            string result = FromEnglish(englishWord, to);

            Console.WriteLine($"\nTranslation: {result}");

            history.Add($"{word} ({from}) → {result} ({to})");
            Pause();
        }

        static string ToEnglish(string word, string fromLang)
        {
            foreach (var pair in translations[fromLang])
            {
                if (pair.Value.Equals(word, StringComparison.OrdinalIgnoreCase) ||
                    pair.Key.Equals(word, StringComparison.OrdinalIgnoreCase))
                {
                    return pair.Key; 
                }
            }
            return null;
        }

        static string FromEnglish(string englishWord, string toLang)
        {
            if (translations[toLang].ContainsKey(englishWord))
                return translations[toLang][englishWord];

            return "[no translation]";
        }

        static void ShowHistory()
        {
            Console.Clear();
            

            if (history.Count == 0)
            {
                Console.WriteLine("No translations yet.");
            }
            else
            {
                foreach (var item in history)
                    Console.WriteLine(item);
            }

            Pause();
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key...");
            Console.ReadKey();
        }
    }
    }

