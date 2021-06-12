using Npgsql;
using System;
using System.Collections.Generic;

namespace TablesSequence
{
    class Program
    {
        static string port = "5433";
        static string conn_param;
        static List<string> tables = new List<string> {
            "countries",
            "cities",
            "districts",
            "types",
            "languages",
            "shops",
            "publishes",
            "authors",
            "books",
            "publish_books",
            "shop_books",
            "workers",
            "roles"
        };
        static void Main(string[] args)
        {
            Console.Write("Database: ");
            string database = Console.ReadLine();
            Console.Write("Password: ");
            conn_param = $"Server=127.0.0.1;Port={port};" +
                $"User Id=postgres;Password={Console.ReadLine()};Database={database};";
            Console.Clear();
            NpgsqlConnection conn = new NpgsqlConnection(conn_param);
            try
            {
                conn.Open();
                foreach (var table in tables)
                {
                     string sql = $"CREATE SEQUENCE serial_{table} OWNED BY {table}.id; ";

                     sql += $"CREATE OR REPLACE FUNCTION before_{table}_id () " +
                         " RETURNS trigger AS $$" +
                         " BEGIN" +
                         $" NEW.id = nextval('serial_{table}');" +
                         " return NEW;" +
                         " END;" +
                         " $$ LANGUAGE plpgsql; ";

                    sql += $"CREATE TRIGGER trigger_{table}_id" +
                        $" BEFORE INSERT ON {table} FOR EACH ROW" +
                        $" EXECUTE PROCEDURE before_{table}_id(); ";

                    var cmd = new NpgsqlCommand(sql, conn);
                     cmd.ExecuteNonQuery();

                     Console.WriteLine($"+ {table}");
                 }
                conn.Close();
            } 
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.ReadKey();
            }
            Console.ReadKey();
        }
    }
}
