using System.Data.SqlClient;
using Dapper;

namespace Dapper_P36
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Test;Integrated Security=True;Connect Timeout=30;";

            Menu menu = new Menu(connStr);

            menu.MainMenu();


        }
    }
}
