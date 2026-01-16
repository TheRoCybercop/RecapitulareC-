namespace OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Instantiere folosind constructorul cu parametri
            Console.WriteLine("Clase Obiecte Constructori Proprietati");
            Student s1 = new Student("Valentin Breaban", 21);
            s1.PrezintaTe();

            //instantiere folosind constructorul default
            Student s2 = new Student();
            s2.Nume = "Valentin"; // Setare proprietate
            s2.Varsta = 22;    // Testăm validarea (va afișa mesaj de eroare și va seta 18)
            s2.PrezintaTe();

            //Accesare membru static
            Console.WriteLine("Total studenți creați:" + Student.NumarStudenti);

            Console.WriteLine("Mostenire si polimorfism");
            // Polimorfism: Declaram tipul 'Animal', dar instanțiem 'Caine' sau 'Pisica'
            Animal animalulMeu = new Caine();
            animalulMeu.ScoateSunet(); // Va afișa "Ham! Ham!"

            animalulMeu = new Pisica();
            animalulMeu.ScoateSunet(); // Va afișa "Miau!"

            Console.WriteLine("Interfata");
            IPrintable doc = new Document("Acesta este un raport oficial.");
            doc.Printeaza();
        }
    }
}
