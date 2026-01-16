using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    //ex 34
    //clasa de baza
    public class Animal
    {
        public string Nume { get; set; }

        // ex 35
        public virtual void ScoateSunet()
        {
            Console.WriteLine("Animalul scoate un sunet generic.");
        }
    }

    // Clasa derivată 1 (ex 34)
    public class Caine : Animal
    {
        // ex 35
        public override void ScoateSunet()
        {
            Console.WriteLine("Câinele latră: Ham! Ham!");
        }
    }

    // Clasa derivată 2 (ex 34)
    public class Pisica : Animal
    {
        public override void ScoateSunet()
        {
            Console.WriteLine("Pisica miaună: Miau!");
        }
    }
}
