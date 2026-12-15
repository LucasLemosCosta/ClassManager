using System;
using System.Collections.Generic;
using Models;

namespace Program
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Manager manager = new Manager();
            List<Classroom> classrooms = new List<Classroom>();
            Console.WriteLine("================================================================================");
            Console.WriteLine("Como utilizar o Programa");
            Console.WriteLine("Digite a letra dentro das [] para selecionar a opção \n Ex: [S]im digite s ou S");

            while(true)
            {
                manager.MainPage(classrooms);
            }
        }
    }
}