using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP
{
        public class Student
        {
            //ex 37
            private string _nume;
            private int _varsta;

        //camp static pentru a număra instanțele create
        public static int NumarStudenti = 0;

            // ex 33
            public string Nume
            {
                get { return _nume; }
                set
                {
                    if (string.IsNullOrEmpty(value))
                        throw new Exception("Numele nu poate fi gol!");
                    _nume = value;
                }
            }

            public int Varsta
            {
                get { return _varsta; }
                set
                {
                    
                    if (value < 18 || value > 100)
                    {
                        Console.WriteLine("Vârsta invalidă! Se va seta implicit la 18.");
                        _varsta = 18;
                    }
                    else
                    {
                        _varsta = value;
                    }
                }
            }

            // ex 32

            // Constructor fără parametri
            public Student()
            {
                _nume = "Luca";
                _varsta = 18;
                NumarStudenti++; 
            }

            // Constructor cu parametri
            public Student(string nume, int varsta)
            {
                Nume = nume;
                Varsta = varsta;
                NumarStudenti++;
            }

            // ex 31
            public void PrezintaTe()
            {
                Console.WriteLine("Salut! Sunt " + Nume + " si am "+Varsta+ " ani.");
            }

            // Destructor 
            ~Student()
            {
                
            }

        }
    }
