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
            string option = "";
            Console.WriteLine("================================================================================");
            Console.WriteLine("Como utilizar o Programa");
            Console.WriteLine("Digite a letra dentro das [] para selecionar a opção \n Ex: [S]im digite s ou S");

            while(true)
            {
                manager.MainPage(classrooms);
            }

            /*
            while (true)
            {
                //! Adicionar uma nova sala 
                bool onFirstTime = classrooms.Count <= 0;
                if (onFirstTime)
                {
                    Console.WriteLine("Deseja Criar Uma Sala? [S]im [N]ão");
                    option = Console.ReadLine() ?? string.Empty;
                    if (option.ToUpper().StartsWith("S"))
                    {
                        try
                        {
                            Console.Write("Nome da Sala: ");
                            string classroomName = Console.ReadLine() ?? string.Empty;
                            classrooms.Add(new Classroom(classroomName));
                        }
                        catch (Exception error)
                        {
                            Console.WriteLine("Erro: " + error.Message);
                            Console.WriteLine("Coloque uma informação valida");
                            continue;
                        }
                    }
                    else continue;
                }
                else
                {
                    Console.WriteLine("==============================================");
                    Console.WriteLine("Painel de edição");
                    Console.WriteLine("1 - [C]riar Sala \n\r2 - [M]odificar Sala \n\r3 - [R]esultado da Sala \n\r4 - [V]er Salas");
                    Console.WriteLine("==============================================");

                    option = Console.ReadLine() ?? string.Empty;
                    if (option.ToUpper().StartsWith("C"))
                    {
                        Console.WriteLine("==============================================");
                        Console.WriteLine("Aba de Criação de Sala");
                        try
                        {
                            Console.Write("Digite o nome da Sala: ");
                            string classroomName = Console.ReadLine() ?? string.Empty;
                            classrooms.Add(new Classroom(classroomName));
                        }
                        catch (Exception error)
                        {
                            Console.WriteLine("Erro: " + error.Message);
                            Console.WriteLine("Coloque uma informação valida");
                        }
                        Console.WriteLine("==============================================");
                    }
                    else if (option.ToUpper().StartsWith("M"))
                    {
                        Console.WriteLine("==============================================");
                        Console.WriteLine("Aba de Modificação de Sala");
                        foreach(Classroom cr in classrooms)
                        {
                            Console.WriteLine("Sala: " + cr.ClassRoomName);
                        }
                        int indexOfClassroom = -1;

                        try
                        {
                            Console.Write("Digite o nome da sala que quer editar: ");
                            string classRoomName = Console.ReadLine() ?? string.Empty;
                            indexOfClassroom = classrooms.FindIndex(x => x.ClassRoomName.ToUpper() == classRoomName.ToUpper());
                            Console.WriteLine(indexOfClassroom);
                        }
                        catch (Exception error)
                        {
                            Console.WriteLine("Erro: " + error.Message);
                            Console.WriteLine("Coloque uma informação valida");
                            continue;
                        }
                        if (indexOfClassroom != -1)
                        {
                            for (int i = 0; i < classrooms[indexOfClassroom].AmountStudant(); i++)
                            {
                                Console.WriteLine($"Estudante {i} - {classrooms[indexOfClassroom].GetStudentByIndex(i)}");
                            }

                            Console.WriteLine("[A]dicionar Aluno ou [R]emover Aluno");
                            option = Console.ReadLine() ?? string.Empty;

                            if (option.ToUpper().StartsWith("A"))
                            {
                                Student student;
                                try
                                {
                                    Console.Write("Digite o nome do Estudante: ");
                                    string nameStudent = Console.ReadLine() ?? string.Empty;
                                    classrooms[indexOfClassroom].AddStudent(nameStudent);
                                }
                                catch (Exception error)
                                {
                                    Console.WriteLine("Erro: " + error.Message);
                                    Console.WriteLine("Coloque uma informação valida");
                                    continue;
                                }
                            }
                            else if (option.ToUpper().StartsWith("R") && classrooms[indexOfClassroom].AmountStudant() > 0)
                            {
                                try
                                {
                                    Console.Write("Digite o nome do Estudante: ");
                                    string nameStudent = Console.ReadLine() ?? string.Empty;
                                    classrooms[indexOfClassroom].RemoveStudent(nameStudent);
                                }
                                catch (Exception error)
                                {
                                    Console.WriteLine("Erro: " + error.Message);
                                    Console.WriteLine("Coloque uma informação valida");
                                    continue;
                                }
                            }

                        }
                        else
                        {
                            Console.WriteLine("A sala não existe");
                            continue;
                        }

                    }


                }


            }
            */
        }
    }
}