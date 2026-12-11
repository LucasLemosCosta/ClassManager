using System;

namespace Models
{
    public class Student
    {
        
        public string Name
        {
            get; 
            private set
            {
                if (value == "")
                {
                    throw new ArgumentException("Nome Invalido");
                }
            }
        }
        public string ClassRoom
        {
            get;
            private set
            {
                if (value == "")
                {
                    throw new ArgumentException("Nome Invalido");
                }
            }
        }

        private int[] grade = new int[4];

        public Student(string name, string classroom)
        {
            this.Name = name;
            this.ClassRoom = classroom;
        }

        public void AddScore(int period,int score) => grade[period] = score;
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

