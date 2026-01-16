using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentApp
{
    internal class StudentManager
    {
        
        private List<Student> _studenti = new List<Student>();
        private int _nextId = 1;

        //CREATE 
        public void AdaugaStudent(string nume, int nota)
        {
            //Validare date
            if (string.IsNullOrWhiteSpace(nume))
                throw new StudentException("Numele nu poate fi gol.");

            if (nota < 1 || nota > 10)
                throw new StudentException("Nota trebuie să fie între 1 și 10.");

            var student = new Student
            {
                Id = _nextId++,
                Nume = nume,
                Nota = nota
            };

            _studenti.Add(student);
        }

        //READ
        public List<Student> GetTotiStudentii()
        {
            return _studenti;
        }

        public Student GetById(int id)
        {
            // LINQ pentru filtrare
            return _studenti.SingleOrDefault(s => s.Id == id);
        }

        //UPDATE
        public void ActualizeazaStudent(int id, string numeNou, int notaNoua)
        {
            var student = GetById(id);
            if (student == null)
                throw new StudentException("Studentul nu a fost găsit.");

            // Validare
            if (notaNoua < 1 || notaNoua > 10) throw new StudentException("Nota invalidă.");

            student.Nume = numeNou;
            student.Nota = notaNoua;
        }

        //DELETE
        public void StergeStudent(int id)
        {
            var student = GetById(id);
            if (student == null)
                throw new StudentException("Studentul nu există.");

            _studenti.Remove(student);
        }

        //LINQ FILTRARE
        public List<Student> GetStudentiPromovati()
        {
            //Folosind LINQ Where și OrderBy 
            return _studenti
                .Where(s => s.Nota >= 5)
                .OrderByDescending(s => s.Nota)
                .ToList();
        }
    }
}
