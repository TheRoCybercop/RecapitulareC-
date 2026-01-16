namespace StudentApp
{
    class Program
    {
        static StudentManager manager = new StudentManager();

        static void Main(string[] args)
        {
            bool ruleaza = true;

            while (ruleaza)
            {
                Console.WriteLine("CATALOG STUDENȚI");
                Console.WriteLine("1. Adauga Student");
                Console.WriteLine("2. Vezi toti studentii");
                Console.WriteLine("3. Actualizeaza Student");
                Console.WriteLine("4. Sterge Student");
                Console.WriteLine("5. Vezi Promovati (LINQ)");
                Console.WriteLine("6. Rulează Teste Unitare");
                Console.WriteLine("0. Ieșire");
                Console.Write("Alege opțiunea: ");

                string optiune = Console.ReadLine();

                try
                {
                    switch (optiune)
                    {
                        case "1": UI_Adauga(); break;
                        case "2": UI_Afiseaza(manager.GetTotiStudentii()); break;
                        case "3": UI_Update(); break;
                        case "4": UI_Sterge(); break;
                        case "5": UI_Afiseaza(manager.GetStudentiPromovati()); break;
                        case "6": RunUnitTests(); break;
                        case "0": ruleaza = false; break;
                        default: Console.WriteLine("Opțiune invalidă!"); break;
                    }
                }
                catch (StudentException ex)
                {
                    Console.WriteLine("EROARE VALIDARE:" + ex.Message);
                }
                catch (FormatException)
                {
                    Console.WriteLine("EROARE INPUT: Te rugăm să introduci numere unde este cazul.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("EROARE NEAȘTEPTATĂ:" + ex.Message);
                }
            }
        }

        // Metode helper pentru UI
        static void UI_Adauga()
        {
            Console.Write("Nume: ");
            string nume = Console.ReadLine();
            Console.Write("Nota: ");
            int nota = int.Parse(Console.ReadLine());

            manager.AdaugaStudent(nume, nota);
            Console.WriteLine("Student adăugat!");
        }

        static void UI_Afiseaza(List<Student> lista)
        {
            if (lista.Count == 0) Console.WriteLine("Lista este goală.");
            foreach (var s in lista) Console.WriteLine(s);
        }

        static void UI_Update()
        {
            Console.Write("ID Student de modificat: ");
            int id = int.Parse(Console.ReadLine());
            Console.Write("Nume Nou: ");
            string nume = Console.ReadLine();
            Console.Write("Nota Nouă: ");
            int nota = int.Parse(Console.ReadLine());

            manager.ActualizeazaStudent(id, nume, nota);
            Console.WriteLine("Student actualizat cu succes!");
        }

        static void UI_Sterge()
        {
            Console.Write("ID Student de sters: ");
            int id = int.Parse(Console.ReadLine());
            manager.StergeStudent(id);
            Console.WriteLine(" Student șters!");
        }

        
        static void RunUnitTests()
        {
            Console.WriteLine("Rulare Teste Unitare");
            var testManager = new StudentManager();

            try
            {
                testManager.AdaugaStudent("Tester", 10);
                if (testManager.GetTotiStudentii().Count == 1)
                    Console.WriteLine("PASS: Adăugare Student");
                else
                    Console.WriteLine("FAIL: Adăugare Student");
            }
            catch { Console.WriteLine("FAIL: Adăugare Student (Exception)"); }

            try
            {
                testManager.AdaugaStudent("Invalid", 11);
                Console.WriteLine("FAIL: Validare Nota (Nu a aruncat eroare)");
            }
            catch (StudentException)
            {
                Console.WriteLine("PASS: Validare Nota (A prins eroarea)");
            }

            // TEST 3: LINQ Filtrare
            testManager.AdaugaStudent("Restanțier", 4);
            var promovati = testManager.GetStudentiPromovati();
            if (promovati.Count == 1 && promovati[0].Nume == "Tester")
                Console.WriteLine("PASS: Filtrare LINQ");
            else
                Console.WriteLine("FAIL: Filtrare LINQ");
        }
    }
}
