using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;

namespace Dapper_P36
{
    public class Menu
    {
        private string m_ConnStr;

        private SqlConnection db;

        public Menu(string connstr)
        {
            m_ConnStr = connstr;
          
            db = new SqlConnection(m_ConnStr);
        }


        public void MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===Main Menu===\n1 - Add student\n2 - Update student\n3 - Remove student\n4 - Show all students\n5 - Add Group\n6 - Update group\n7 - Delete group\n0 - Exit");
                switch (getint("Your choice: "))
                {
                    case 0:
                        Console.WriteLine("Exiting...");
                        return;
                    case 1:
                        AddStudent();
                        break;
                    case 2:
                        UpdateStudent();
                        break;
                    case 3:
                        DeleteStudent();
                        break;
                    case 4:
                        ShowAllStudents();
                        break;
                    case 5:
                        AddGroup();
                        break;
                    case 6:
                        UpdateGroup();
                        break;
                    case 7:
                        DeleteGroup();
                        break;
                    default:
                        Console.WriteLine("Choose from 0 to 4");
                        break;
                }
            }
        }


        public void DeleteGroup()
        {
            int id = getint("Enter group id: ");

            db.Execute("DELETE FROM GroupStudents WHERE GroupId = @Id", new { Id = id });
            int rows = db.Execute("DELETE FROM [Group] WHERE Id = @Id", new { Id = id });

            Console.WriteLine($"{rows} groups deleted.");
            Console.WriteLine("Press Enter to continue");
            Console.ReadLine();
        }


        public void UpdateGroup()
        {
            Console.Clear();
            while (true)
            {
                Console.Clear();
                Console.WriteLine("===Group Update Menu===\n1 - Change name\n2 - Add student to group\n3 - Remove student from group\n0 - Back to Main Menu");
                switch (getint("Your choice: "))
                {
                    case 0:
                        Console.WriteLine("Press Enter to continue");
                        Console.ReadLine();
                        break;
                    case 1:
                        db.Execute("UPDATE [Group] SET GroupName = @Name WHERE Id = @Id",new { Id = getint("Enter group id: "), Name = getstring("Enter new group name: ") });
                        Console.WriteLine("Group name updated.");
                        break;

                    case 2:
                        db.Execute("INSERT INTO GroupStudents (GroupId, StudentId) VALUES (@GroupId, @StudentId)",new { GroupId = getint("Enter group id: "), StudentId = getint("Enter student id: ") });
                        Console.WriteLine("Student added to group.");
                        break;

                    case 3:
                        db.Execute("DELETE FROM GroupStudents WHERE GroupId = @GroupId AND StudentId = @StudentId",new { GroupId = getint("Enter group id: "), StudentId = getint("Enter student id: ") });
                        Console.WriteLine("Student removed from group.");
                        break;

                    default:
                        Console.WriteLine("Choose from 0 to 3.");
                        break;
                }
            }
        }


        public void AddStudentToGroup()
        {

            int studentsCount = getint("How many students you want to add: ");
            string insertStudentSql = "INSERT INTO GroupStudents (GroupId, StudentId) VALUES (@GroupId, @StudentId)";

            int added = 0;
            int groupid = getint("Enter group id:");
            for (int i = 0; i < studentsCount; i++)
            {
                int studentId = getint($"Enter student {i + 1} ID: ");
                added += db.Execute(insertStudentSql, new { GroupId = groupid, StudentId = studentId });
            }

            Console.WriteLine($"students added: {added}");
        }


        public void AddGroup()
        {
            Console.Clear();
            string groupName = getstring("Enter group name: ");

            string insertGroupSql = "INSERT INTO [Group] (GroupName) VALUES (@GroupName);";
            int rows = db.Execute(insertGroupSql, new { GroupName = groupName });

            Console.WriteLine($"{rows} Groups added");

            Console.WriteLine("Press Enter to continue");
            Console.ReadLine();
        }



        public void AddStudent()
        {
            Console.Clear();
            string sql = "INSERT INTO Students (Name,Age,Adress,Email,Year) VALUES (@Name,@Age,@Adress,@Email,@Year)";

            var student1 = new Student { Name = getstring("Enter name: "), Age = getint("Enter age: "), Adress = getstring("Enter adress: "), Email = getstring("Enter email: "), Year = getint("Enter year of study: ")};

            int rows = db.Execute(sql, student1);
            Console.WriteLine($"Changed rows {rows}");

            Console.WriteLine("Press Enter to continue");
            Console.ReadLine();
        }


        public void UpdateStudent()
        {
            Console.Clear();
            while(true)
            {
                Console.Clear();
                Console.WriteLine("===Update Menu===\n1 - Change name\n2 - Change age\n3 - Change adress\n4 - Change email\n5 - Change year of study\n0 - Back to Main Menu");
                switch (getint("Your choice: "))
                {
                    case 0:
                        Console.WriteLine("Back to Main Menu");
                        Console.WriteLine("Press Enter to continue");
                        Console.ReadLine();
                        return;
                    case 1:
                        Console.Clear();
                        db.Execute("UPDATE Students SET NAME = @name WHERE Id = @Id",new {id = getint("Enter student id: "),name = getstring("Enter new name: ")});
                        Console.WriteLine("Press Enter to continue");
                        Console.ReadLine();
                        break;
                    case 2:
                        Console.Clear();
                        db.Execute("UPDATE Students SET AGE = @Age WHERE Id = @Id", new { id = getint("Enter student id: "), Age = getint("Enter new age: ") });
                        Console.WriteLine("Press Enter to continue");
                        Console.ReadLine();
                        break;
                    case 3:
                        Console.Clear();
                        db.Execute("UPDATE Students SET ADRESS = @Adress WHERE Id = @Id", new { id = getint("Enter student id: "), Adress = getstring("Enter new adress: ") });
                        Console.WriteLine("Press Enter to continue");
                        Console.ReadLine();
                        break;
                    case 4:
                        Console.Clear();
                        db.Execute("UPDATE Students SET EMAIL = @Email WHERE Id = @Id", new { id = getint("Enter student id: "), Email = getstring("Enter new email: ") });
                        Console.WriteLine("Press Enter to continue");
                        Console.ReadLine();
                        break;
                    case 5:
                        Console.Clear();
                        db.Execute("UPDATE Students SET YEAR = @Year WHERE Id = @Id", new { id = getint("Enter student id: "), Year = getint("Enter new year of study: ") });
                        Console.WriteLine("Press Enter to continue");
                        Console.ReadLine();
                        break;
                    default:
                        Console.WriteLine("Choose from 0 to 5");
                        Console.WriteLine("Press Enter to continue");
                        Console.ReadLine();
                        break;
                }
            }
        }



        public void DeleteStudent()
        {
            int rows = db.Execute("DELETE FROM Students WHERE Id = @Id", new { id = getint("Enter student id: ") });
            Console.WriteLine($"{rows} Students Deleted");
            Console.WriteLine("Press Enter to continue");
            Console.ReadLine();
        }


        public void ShowStudent(Student obj)
        {
            Console.WriteLine($"{obj.Id} | {obj.Name} | {obj.Age} | {obj.Adress} | {obj.Email} | {obj.Year}");
        }


        public void ShowAllStudents()
        {
            var students = db.Query<Student>("SELECT * FROM STUDENTS").ToList();

            Console.WriteLine("=== Students List ===");
            Console.WriteLine("ID | Name | Age | Address | Email | Year");
            Console.WriteLine("-------------------------------------------");

            foreach (var s in students)
            {
                ShowStudent(s);
            }
            Console.WriteLine("Press Enter to continue");
            Console.ReadLine();
        }

        public string getstring(string message)
        {
            Console.Write(message);
            return Console.ReadLine();
        }


        public int getint(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out int result))
                {
                    return result;
                }
                else
                {
                    Console.WriteLine("Invalid input, please enter a number!");
                }
            }
        }
    }
}
