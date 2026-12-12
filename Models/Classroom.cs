using System;
using Models;
using System.Collections.Generic;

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

        public void RemoveStudent(string nameStudent) =>
            Console.WriteLine(students.Remove(students.Find(x => x.Name == nameStudent)) ?
                "Aluno Removido" :
                "Aluno Inexistente"
            );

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