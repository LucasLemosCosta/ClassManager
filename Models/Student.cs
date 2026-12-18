using System;

namespace Models
{
    public class Student
    {
        
        public string Name{get; private set;}
        public string ClassRoom{get; private set;}
        private int[] grade = new int[4];

        
        public Student(string name, string classroom)
        {
            this.Name = name;
            this.ClassRoom = classroom;
        }


        public void AddScore(int period,int score) => grade[period] = score;
        public void ShowNotes()
        {
            for(int i = 0 ; i < grade.Length; i++)
            {
                Console.WriteLine($"{i + 1} Bi = {grade[i - 1]}");
            }
        }
        public int Avarege()
        {
            int avarege = 0;
            foreach(int score in grade)
            {
                avarege += score;
            }
            avarege /= grade.Length;
            return avarege;
        }
    }

}

