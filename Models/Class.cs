using System;
using Models;
using System.Collections.Generic;

namespace Models;

internal class Class
{
    public string Turma
    {
        get;
        set
        {
            if (value == "")
            {
                throw new ArgumentException("Nome da Turma Invalida");
            }
        }
    }
    private List<Student> students = new List<Student>();

    public void AddStudent(string nameStudent) => students.Add(new Student(nameStudent, Turma));

    public void RemoveStudent(string nameStudent) =>

        Console.WriteLine(students.Remove(students.Find(x => x.Name == nameStudent)) ?
            "Aluno Removido" :
            "Aluno Inexistente"
        );
    public float AvaregeClassRoom()
    {
        int avarege = 0;
        foreach(Student student in students)
        {
            avarege += student.Avarege();
        }
        avarege /= students.Count;
        return avarege;
    }

}