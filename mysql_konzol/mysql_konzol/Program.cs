using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySqlConnector;

namespace mysql_konzol
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = "server=localhost;user=root;password=;database=diak_gyak;";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    Console.WriteLine("kapcsolodas sikeres");

                    string sqlCommand = "select * from diakok;";
                    MySqlCommand cmd = new MySqlCommand(sqlCommand, conn);
                    MySqlDataReader reader = cmd.ExecuteReader();


                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["nev"],-20} - {reader["eletkor"],-4} éves - {reader["osztaly"]}");
                    }
                    conn.Close();

                    /*conn.Open();
                    insert into
                    /*Console.WriteLine("Új diak felvetele:");
                    Console.Write("Nev: ");
                    string nev=Console.ReadLine();
                    Console.Write("kor: ");
                    int kor =int.Parse(Console.ReadLine());
                    Console.Write("Osztály: ");
                    string osztaly = Console.ReadLine();

                    string insertSql = $"insert into diakok (nev,eletkor,osztaly) values (@nev,@kor,@osztaly);";
                    
                    MySqlCommand insertCmd = new MySqlCommand(insertSql, conn);
                    insertCmd.Parameters.AddWithValue("@nev", nev);
                    insertCmd.Parameters.AddWithValue("@kor", kor);
                    insertCmd.Parameters.AddWithValue("@osztaly", osztaly);
                    insertCmd.ExecuteNonQuery();
                    Console.WriteLine("uj diak hozzáadva");
                    conn.Close();*/
                    conn.Open();
                    //update
                    string updateSql = "Update diakok set eletkor=30 where nev='Rayen Letarnau'";
                    MySqlCommand updateCmd = new MySqlCommand(updateSql, conn);
                    updateCmd.ExecuteNonQuery();
                    Console.WriteLine("adatok frissítve!");
                    conn.Close();

                    //delete
                    conn.Open();
                    string deleteSql = "Delete from diakok where nev='Barta Gergő'";
                    MySqlCommand deleteCmd = new MySqlCommand(deleteSql, conn);
                    deleteCmd.ExecuteNonQuery();
                    Console.WriteLine("törölve");
                    conn.Close();


                }
                catch (Exception ex)
                {
                    Console.WriteLine("Hiba "+ ex.Message);
                }
            }

            Console.ReadKey();
        }
    }
}
