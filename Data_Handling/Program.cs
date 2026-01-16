using System.Text.RegularExpressions;

namespace Data_Handling
{
    class Student
    {
        public string Nume { get; set; }
        public int Nota { get; set; }
        internal class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Hello, World!");
                //datastructures();
                //stringsregex();
                //datetime();
                LINQ();
            }
            static void datastructures()
            {
                //ex 21
                Console.WriteLine("Exercitiul 21");
                int[] numere = { 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };
                int suma = 0;

                foreach (int numar in numere)
                {
                    suma += numar;
                }
                Console.WriteLine("Suma este:" + suma);

                //ex 22
                Console.WriteLine("Exercitiul 22");

                List<Student> studenti = new List<Student>
                {
                    new Student { Nume = "Luca", Nota = 9 },
                    new Student { Nume = "Valentin", Nota = 4 },
                    new Student { Nume = "Elena", Nota = 7 }
                };

                Console.WriteLine("Studenti promovati:");
                foreach (var student in studenti)
                {
                    if (student.Nota >= 5)
                    {
                        Console.WriteLine($"{student.Nume} (Nota: {student.Nota})");
                    }
                }

                //ex 23
                Console.WriteLine("Exercitiul 23");

                int[] date = { 2, 4, 6 };
                var rezultat = CalculeazaStatistici(date);
                Console.WriteLine("Suma:" + rezultat.suma + " Media:" + rezultat.media);
            }

            static void stringsregex()
            {
                //ex 24
                Console.WriteLine("Exercitiul 24");
                Console.WriteLine("Scrie un cuvant:");
                string input;
                input = Console.ReadLine();
                Console.WriteLine("Stringul inversat este:" + inverseazaString(input));

                //ex 25
                Console.WriteLine("Exercitiul 25");
                //test
                Console.WriteLine(EsteEmailValid("test@domeniu.com"));
                Console.WriteLine(EsteEmailValid("test_domeniu.com"));
            }

            static void datetime()
            {
                //ex 26
                Console.WriteLine("Exercitiul 26");
                DateTime dataCurenta = DateTime.Now;
                Console.WriteLine(dataCurenta.ToString("dd-MM-yyyy"));
                //ex 27
                Console.WriteLine("Exercitiul 27");
                DateTime dataStart = new DateTime(2004, 3, 21);
                DateTime dataFinal = DateTime.Now;

                TimeSpan diferenta = dataFinal - dataStart;

                Console.WriteLine("Au trecut " + diferenta.Days + " de zile din data de 21.03.2004.");
                Console.WriteLine("Total ore:" + diferenta.TotalHours);

            }

            static void LINQ()
            {
                //ex 28
                Console.WriteLine("Exercitiul 28");
                Dictionary<int, string> produse = new Dictionary<int, string>();

                produse.Add(101, "Desktop");
                produse.Add(102, "Mouse");
                produse.Add(103, "Tastatură");

                Console.WriteLine("Produsul 102 este:" + produse[102]);

                foreach (var produs in produse)
                {
                    Console.WriteLine("ID:" + produs.Key + Environment.NewLine + "Nume:" + produs.Value);
                }

                //ex 29
                Console.WriteLine("Exercitiul 29");

                List<int> valori = new List<int> { 5, 12, 8, 3, 20, 15, 4 };

                var numereMari = valori.Where(n => n > 10);
                Console.WriteLine("Numere > 10: " + string.Join(", ", numereMari));

                var sortate = valori.OrderBy(n => n);
                Console.WriteLine("Sortate: " + string.Join(", ", sortate));

                int numarElemente = valori.Count();
                int sumaTotala = valori.Sum();
                double media = valori.Average();

                Console.WriteLine("Total:" + numarElemente + Environment.NewLine + "Suma:" + sumaTotala + Environment.NewLine +  "Media:" + media);

            }

            static string inverseazaString(string input)
            {
    
                char[] caractere = input.ToCharArray();

                Array.Reverse(caractere);

                return new string(caractere);
            }

            static bool EsteEmailValid(string email)
            {
                
                string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

                return Regex.IsMatch(email, pattern);
            }

            static (int suma, double media) CalculeazaStatistici(int[] numere)
            {
                int s = 0;
                foreach (int n in numere) s += n;

                double m = (double)s / numere.Length;

                return (s, m); 
            }
        }
    }
}
