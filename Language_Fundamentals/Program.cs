namespace Language_Fundamentals
{
    internal class Program
    {
        public class ParolaSlabaException : Exception
        {
            public ParolaSlabaException(string mesaj) : base(mesaj)
            {
            }
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            //sintaxăVariabile();
            //operatoriExpresii();
            //controlFlow();
            //ex 16
            //int a;
            //a=int.Parse(Console.ReadLine());
            //Console.WriteLine(metoda(a));
            errorHandlingDebugging();
            //ex 19
            
        }
        static void sintaxăVariabile()
        {
            //ex 9
            int a = 1;
            double b = 1.4;
            string c = "Hello";
            bool d = true;
            DateTime e = DateTime.Now;
            //ex 11
            const double PI = 3.14159;
            const int TVA = 19;
            Console.WriteLine("Int-ul este " + a + ",double-ul este " + b + ",stringul este " + c + " boolul este " + d + " iar DateTimeul este " + e + " PI-ul este " + PI + " iar TVA-ul este " + TVA);

        }

        static void operatoriExpresii()
        {
            //ex 12
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());
            int c = int.Parse(Console.ReadLine());
            int d = (a + b + c) / 3;
            Console.WriteLine("Media numerelor este " + d);
            //ex13
            Console.WriteLine("Acum scrie varsta:");
            int varsta = int.Parse(Console.ReadLine());
            Console.WriteLine("Acum scrie un email valid:");
            string email = Console.ReadLine();
            bool email_bun = email.Contains('@');
            bool varsta_ok = false;
            if (varsta >= 18)
            {
                varsta_ok = true;
            }
            if (varsta_ok && email_bun)
            {
                Console.WriteLine("Varsta si mailul utilizatorului sunt corecte");
            }
            else
            {
                Console.WriteLine("Varsta sau mailul utilizatorului nu sunt corecte");
            }

        }

        static void controlFlow()
        {
            //ex 14
            double n;
            Console.Write("Scrie un numar:");
            n = double.Parse(Console.ReadLine());
            if (n > 0)
            {
                Console.WriteLine("Numarul tastat este pozitiv");
            }
            if (n < 0)
            {
                Console.WriteLine("Numarul tastat este negativ");
            }
            if (n == 0)
            {
                Console.WriteLine("Numarul tastat este zero");
            }
            //ex 15

            Console.WriteLine("Acum voi afisa numerele pare de la 1 la 100 folosind for");
            int s = 0;
            int i = 0;
            for (i = 0; i < 50; i++)
            {
                s = s + 2;
                Console.WriteLine(s);
            }
            Console.WriteLine("Acum voi afisa numerele pare de la 1 la 100 folosind while");
            s = 0;
            i = 0;
            while (i < 50)
            {
                s += 2;
                Console.WriteLine(s);
                i++;
            }
            Console.WriteLine("Acum voi afisa numerele pare de la 1 la 100 folosind foreach");
            var listaNumere = Enumerable.Range(1, 100);
            foreach (int numar in listaNumere)
            {
                if (numar % 2 == 0)
                {
                    Console.WriteLine(numar + " ");
                }
            }
            {
            }
        }

        static int metoda(int x)
        {
            int s = 1;
            int y = x;
            while(y > 0)
            {
                s = s * y;
                y = y - 1;
            }
            return s;
        }

        static void errorHandlingDebugging()
        {
            //ex 18
            {
                int numarator = 10;
                int numitor = 0;
                int rezultat = 0;

                try
                {
                    Console.WriteLine("Încercăm să efectuăm împărtirea...");
                    rezultat = numarator / numitor;
                    Console.WriteLine("Rezultatul este:" + rezultat);
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine("EROARE: Nu se poate împărti la zero!");
                    Console.WriteLine("Mesaj de sistem:" + ex.Message);
                }
                finally
                {
                    Console.WriteLine("Operatiunea de calcul s-a încheiat (indiferent de rezultat).");
                }

                Console.WriteLine("Programul continuă executia...");
            }
            //ex 19
            {
                try
                {
                    Console.Write("Setează o parolă nouă: ");
                    string input = Console.ReadLine();

                    // Apelăm metoda care poate arunca excepția definită mai sus
                    SeteazaParola(input);
                }
                catch (ParolaSlabaException ex) // Aici folosim clasa definită mai sus
                {
                    Console.WriteLine($"[EROARE SECURITATE]: {ex.Message}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Altă eroare: {ex.Message}");
                }
            }

        }
        static void SeteazaParola(string parola)
        {
            if (parola.Length < 6)
            {
                // Putem folosi excepția pentru că este vizibilă în clasa Program
                throw new ParolaSlabaException("Parola este prea scurtă! Minim 6 caractere.");
            }

            if (!parola.Contains("@"))
            {
                throw new ParolaSlabaException("Parola trebuie să contină caracterul '@'.");
            }

            Console.WriteLine("Parola a fost setată cu succes!");
        }
    }
}
