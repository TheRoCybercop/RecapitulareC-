namespace RecapitulareC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int total = 0;

            
            for (int i = 1; i < 5; i++)
            {
                total = total + i;
            }

            Console.WriteLine("Rezultatul final: " + total);
        }
    }
}
