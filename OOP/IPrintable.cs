using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
    //ex36
    internal interface IPrintable
    {
        void Printeaza(); //semnătura metodei
    }

    public class Document : IPrintable
    {
        public string Continut { get; set; }

        public Document(string text)
        {
            Continut = text;
        }

        public void Printeaza()
        {
            Console.WriteLine("----------------");
            Console.WriteLine("PRINT DOCUMENT:");
            Console.WriteLine(Continut);
            Console.WriteLine("----------------");
        }
    }
}
