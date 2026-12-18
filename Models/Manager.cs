using System;
using Models;

namespace Models
{
    internal class Manager
    {
        private bool firstTime = true;
        private string option = string.Empty;


        #region Painels
        public void MainPage(List<Classroom> classrooms)
        {

            if (firstTime)
            {
                Console.WriteLine("================================================================================");
                Console.WriteLine("Primeira Página Criar ou Sair");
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
                        return;
                    }
                }
                firstTime = false;
            }
            else
            {
                OpitionPanel(classrooms);
            }

        }

        private void OpitionPanel(List<Classroom> classrooms)
        {
            option = string.Empty;
            Console.WriteLine("==============================================");
            Console.WriteLine("Painel de Opções");
            Console.WriteLine("1 - [C]riar Sala \n\r2 - [G]erenciar alunos \n\r3 - [R]esultado da Sala \n\r4 - [V]er Salas");
            Console.Write("Digite a letra da opção para continuar: ");
            option = Console.ReadLine() ?? "";
            //TODO Adicionar os métodos de opção 
            switch (option.ToUpper())
            {

                case "C":
                    CreateClassroomPanel(classrooms);
                    break;

                case "G":
                    ModifyClassroomPanel(classrooms);
                    break;

                case "R":
                    //* Método resultado da sala
                    break;

                case "V":
                    ListClassPanel(classrooms);
                    break;
            }

        }

        private void CreateClassroomPanel(List<Classroom> classrooms)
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
        }
        private void ModifyClassroomPanel(List<Classroom> classrooms)
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("Aba de Modificação de Sala");
            Console.WriteLine("Salas do Sistema:");
            int indexClassroom = -1;

            foreach (Classroom cr in classrooms)
            {
                Console.WriteLine(" -> Sala: " + cr.ClassRoomName);
            }

            try
            {
                Console.Write("Digite o nome da sala que quer editar: ");
                string classRoomName = Console.ReadLine() ?? string.Empty;
                indexClassroom = classrooms.FindIndex(x => x.ClassRoomName.ToUpper() == classRoomName.ToUpper());
            }
            catch (Exception error)
            {
                Console.WriteLine("Erro: " + error.Message);
                Console.WriteLine("Coloque uma informação valida");
            }

            if (indexClassroom != -1)
            {
                StudentManagement(classrooms,indexClassroom);
            }
            else
            {
                Console.WriteLine("Sala não encontrada");
            }
        }

        private void StudentManagement(List<Classroom> classrooms,int indexClassroom)
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("Aba de adicionar,remover e atribuir nota alunos");
            Console.WriteLine("Alunos no Sistema:");
            for (int i = 0; i < classrooms[indexClassroom].AmountStudant(); i++)
            {
                Console.WriteLine($" -> Estudante {i} - {classrooms[indexClassroom].GetStudentByIndex(i)}");
            }

            Console.WriteLine("[A]dicionar Aluno , [R]emover Aluno, [N]ota do aluno [S]air");
            option = Console.ReadLine() ?? string.Empty;
            if (option.ToUpper().StartsWith("A"))
            {
                AddStudent(classrooms, indexClassroom);
            }
            else if (option.ToUpper().StartsWith("R") && classrooms[indexClassroom].AmountStudant() > 0)
            {
                RemoveStudent(classrooms, indexClassroom);
            }
            else if(option.ToUpper().StartsWith("N"))
            {
               ApplyNote(classrooms,indexClassroom); 
            }

            Console.WriteLine("Deseja Adicionar ou remover algum aluno?");
            Console.WriteLine("[S]im ou [N]ão");
            option = Console.ReadLine() ?? string.Empty;
            if(option.ToUpper().StartsWith("S"))
            {
                StudentManagement(classrooms,indexClassroom);
            }

        }

        private void ListClassPanel(List<Classroom> classrooms)
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("Salas Registradas: ");
            foreach (Classroom cr in classrooms)
            {
                Console.WriteLine($" -> {cr.ClassRoomName}");
            }
            Console.Write("Aperte Enter Para Continuar: ");
            Console.ReadLine();
        }
        #endregion

        #region FunctionsPageor(int i = 0; i < students[index];
        private void AddStudent(List<Classroom> classrooms, int indexClassroom)
        {
            try
            {
                Console.Write("Digite o nome do Estudante: ");
                string nameStudent = Console.ReadLine() ?? string.Empty;
                classrooms[indexClassroom].AddStudent(nameStudent);
                Console.WriteLine($"Aluno : {nameStudent} adicionado a sala {classrooms[indexClassroom].ClassRoomName}");
            }
            catch (Exception error)
            {
                Console.WriteLine("Erro: " + error.Message);
                Console.WriteLine("Coloque uma informação valida");
            }
        }

        private void RemoveStudent(List<Classroom> classrooms, int indexClassroom)
        {
            try
            {
                Console.Write("Digite o nome do Estudante: ");
                string nameStudent = Console.ReadLine() ?? string.Empty;
                bool wasRemove = classrooms[indexClassroom].RemoveStudent(nameStudent);
                if(wasRemove)
                    Console.WriteLine($"Aluno : {nameStudent} removido da sala {classrooms[indexClassroom].ClassRoomName}");
                else
                    Console.WriteLine("Aluno não encontrado");
            }
            catch (Exception error)
            {
                Console.WriteLine("Erro: " + error.Message);
                Console.WriteLine("Coloque uma informação valida");
            }

        }

        private void ApplyNote(List<Classroom> classrooms, int indexClassroom)
        {
            Console.Write("Digite o nome do Estudante: ");
            try
            {    
                string nameStudent = Console.ReadLine() ?? string.Empty;
                classrooms[indexClassroom].ApplyNoteOfStudentByName(nameStudent);
            }
            catch(Exception error)
            {
                Console.WriteLine("Error: " + error.Message);
            }
            
        }
        #endregion
    }

}