using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentApp
{
    public class Student
    {
        public int Id { get; set; }
        public string Nume { get; set; }
        public int Nota { get; set; }

        public override string ToString()
        {
            return "ID:" + Id + " " + "Nume:" + Nume + " " + "Notă:" +Nota;
        }
    }

    
    public class StudentException : Exception
    {
        public StudentException(string message) : base(message) { }
    }
}
