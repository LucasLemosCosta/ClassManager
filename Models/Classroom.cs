using System;
using Models;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Models
{
    internal class Classroom
    {
        public string ClassRoomName{get; private set;}

        private List<Student> students = new List<Student>();

        public Classroom(string classRoomName)
        {
            this.ClassRoomName = classRoomName;
        }

        public void AddStudent(string nameStudent) => students.Add(new Student(nameStudent, ClassRoomName));

        public bool RemoveStudent(string nameStudent) => students.Remove(students.Find(x => x.Name.ToUpper() == nameStudent.ToUpper()));
     
        public void ApplyNoteOfStudentByName(string studentName)
        {
            int index = 0;
            index = students.FindIndex(x => x.Name.ToUpper() == studentName.ToUpper());
            bool quit = false;
            if(index == -1)
            {
                Console.WriteLine("Aluno não encontrado");
            }
            while(!quit && index != -1)
            {
                Console.WriteLine("Deseja adicionar nota para o aluno: " + studentName);
                Console.Write("[S]im ou [N]ão");
                string option = Console.ReadLine() ?? string.Empty;
                if(option.ToUpper().StartsWith("S"))
                {
                    Console.WriteLine("Notas do aluno(a): " + studentName);
                    students[index].ShowNotes();
                    try
                    {
                        Console.Write("Digite o bimestre");
                        int bimestre = int.Parse(Console.ReadLine() ?? string.Empty);
                        Console.Write("Digite a nota");
                        int note = int.Parse(Console.ReadLine() ?? string.Empty);

                        students[index].AddScore(bimestre,note);
                    }
                    catch(Exception error)
                    {
                        Console.WriteLine("Error: " + error.Message);
                        Console.WriteLine("Coloque um dado valido");
                    }    
                }
            }
        }
        public int AmountStudant() => students.Count();
        public string GetStudentByIndex(int index) => students[index].Name;

        public float AvaregeClassRoom()
        {
            int avarege = 0;
            foreach (Student student in students)
            {
                avarege += student.Avarege();
            }
            avarege /= students.Count;
            return avarege;
        }

    }
}