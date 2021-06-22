using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generation
{
    class Program
    {
        static string port = "5433";
        static string conn_param;
        static NpgsqlConnection conn = null;

        static void Main(string[] args)
        {

            Console.Write("Database: ");
            string database = Console.ReadLine();
            Console.Write("Password: ");
            conn_param = $"Server=127.0.0.1;Port={port};" +
                $"User Id=postgres;Password={Console.ReadLine()};Database={database};";
            Console.Clear();
            conn = new NpgsqlConnection(conn_param);
            try
            {
                conn.Open();

                Console.Write("Fill roles? y/n: ");
                if (Console.ReadLine() == "y")
                {
                    fill_roles();
                }
                fill_types();           //types
                fill_languages();       //languages
                fill_countries();       //countries
                fill_cities();          //cities
                fill_districts();       //districts
                

                fill_table("authors", Author.parameters, get_authors());  
                fill_table("books", Book.parameters, get_books());
                fill_table("publishes", Publish.parameters, get_publishes());
                fill_table("publish_books", Publish_Book.parameters, get_publish_books());
                fill_table("shops", Shop.parameters, get_shops());
                fill_table("shop_books", Shop_Book.parameters, get_shop_books());

                conn.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.ReadKey();
            }
            Console.ReadKey();
        }

        /// <summary>
        /// Заполняет таблицу записями
        /// </summary>
        /// <param name="name">таблица</param>
        /// <param name="parameters">параметры, через ','</param>
        /// <param name="records">значения, через ','</param>
        static void fill_table(string name, string parameters, List<string> records)
        {
            Console.WriteLine($"\n---{name}---");
            int i = 0;
            foreach (var record in records)
            {
                var sql = $"INSERT INTO {name} ({parameters}) VALUES({record});";
                var cmd = new NpgsqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
                Console.WriteLine($"{++i}/{records.Count}");
            }
        }
        static void fill_roles()
        {
            Console.WriteLine("\n---roles---");
            var records = new List<string> { "admin", "seller", "librarian" };
            foreach (var record in records)
            {
                try
                {
                    var sql = $"INSERT INTO roles (role) VALUES('{record}');";
                    var cmd = new NpgsqlCommand(sql, conn);
                    cmd.ExecuteNonQuery();
                    Console.WriteLine($"+ {record}");
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                    Console.ReadKey();
                    continue;
                }
            }
        }

        static void fill_languages()
        {
            try
            {
                var languages = new List<string> { "русский", "английский", "украинский", "польский","македонский",
                "словацкий", "чешский", "белорусский", "испанский", "китайский"}; //10 
                Console.WriteLine("\n---languages---");
                foreach (var language in languages)
                {
                    var sql = $"INSERT INTO languages (language) VALUES('{language}');";
                    var cmd = new NpgsqlCommand(sql, conn);
                    cmd.ExecuteNonQuery();
                    Console.WriteLine($"+ {language}");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.ReadKey();
                return;
            }

        }
        static void fill_countries()
        {
            try 
            { 
                var countries = new List<string> { "Россия", "Беларусь", "Польша", "ДНР", "Украина",
                    "Чехия", "Швеция", "Испания", "Италия", "Китай"};//10
                Console.WriteLine("\n---countries---");
                foreach (var country in countries)
                {
                    var sql = $"INSERT INTO countries (country) VALUES('{country}');";
                    var cmd = new NpgsqlCommand(sql, conn);
                    cmd.ExecuteNonQuery();
                    Console.WriteLine($"+ {country}");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.ReadKey();
                return;
            }
        }
        static void fill_cities()
        {
            try
            { 
                var cities = new List<string> { "Донецк", "Енакиево", "Шахтерск",
                        "Харцызск", "Макеевка", };//5
                var countries_id = get_records_id("countries", 2);

                Console.WriteLine("\n---cities---");
                foreach (var country_id in countries_id)
                {
                    foreach (var city in cities)
                    {
                        var sql = $"INSERT INTO cities (city, country_id) VALUES('{city}', {country_id});";
                        var cmd = new NpgsqlCommand(sql, conn);
                        cmd.ExecuteNonQuery();
                        Console.WriteLine($"+ {city}, {country_id}");
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.ReadKey();
                return;
            }
        }
        static void fill_districts()
        {
            try 
            { 
                Console.WriteLine("\n---districts---");
                var districts = new List<string>{ "Петровский", "Пролетарский", "Буденновский", "Киевский",
                    "Кировский", "Ворошиловский", "Ленинский", "Калининский", "Куйбышевский", "Цветочный"}; //10

                var sql = $"SELECT id FROM cities WHERE city='Донецк';";

                var cmd = new NpgsqlCommand(sql, conn);
                NpgsqlDataReader rdr = cmd.ExecuteReader();
                int city_id;
                if (rdr.Read())
                {
                    city_id = rdr.GetInt32(0);
                }
                else
                {
                    Console.WriteLine("Город 'Донецк' не найден");
                    return;
                }
                rdr.Close();

                foreach (var district in districts)
                {
                    sql = $"INSERT INTO districts (district, city_id) VALUES('{district}', {city_id});";
                    cmd = new NpgsqlCommand(sql, conn);
                    cmd.ExecuteNonQuery();
                    Console.WriteLine($"+ {district}, {city_id}");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.ReadKey();
                return;
            }
        }
        static void fill_types()
        {
            try
            {
                var types = new List<string> { "государственный", "частный", "ОАО", "ЗАО",
                    "ООО", "СПД", "ЧП", "ИП", "АО", "ПАО" };//10
                Console.WriteLine("\n---types---");
                foreach (var type in types)
                {
                    var sql = $"INSERT INTO types (type) VALUES('{type}');";
                    var cmd = new NpgsqlCommand(sql, conn);
                    cmd.ExecuteNonQuery();
                    Console.WriteLine($"+ {type}");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.ReadKey();
                return;
            }
        }
        

        /// <summary>
        /// Получает список id записей таблиц
        /// </summary>
        /// <param name="table">таблица</param>
        /// <param name="limit">максимальное количество</param>
        /// <returns></returns>
        static List<int> get_records_id(string table, int limit)
        {
            var sql = $"SELECT id FROM {table} LIMIT {limit};";

            var cmd = new NpgsqlCommand(sql, conn);

            NpgsqlDataReader rdr = cmd.ExecuteReader();
            var records_id = new List<int>();
            while (rdr.Read())
            {
                records_id.Add(rdr.GetInt32(0));
            }
            rdr.Close();
            return records_id;
        }
        static List<string> get_authors()
        {
            List<int> countries_id = get_records_id("countries", 10);

            var names = new List<string> { "Александр", "Иван", "Сергей", "Алексей",
            "Петр", "Валентин", "Дмитрий", "Даниил", "Юрий", "Евгений" };//10

            var surnames = new List<string> { "Петров", "Иванов", "Смирнов",
            "Авраменко", "Афанасьев", "Казначеев", "Трищенко", "Марченко", "Калинник", "Псарев" };//10

            var patronages = new List<string> { "Александрович", "Иванович", "Сергеевич",
            "Алексеевич", "Петрович", "Валентинович", "Дмитриевич", "Даниилович", "Юрьевич", "Евгеньевич" };//10

            var authors = new List<string>();
            var rand = new Random();

            //foreach (var surname in surnames)
            //{
                foreach (var name in names)
                {
                    foreach (var patronage in patronages)
                    {
                        foreach (var country_id in countries_id)
                        {
                            var author = new Author //1910 - 1935
                            {
                                name = name,
                                surname = surnames.ElementAt(rand.Next(0, surnames.Count - 1)),
                                patronage = patronage,
                                country_id = country_id,
                                birthday = "19" + rand.Next(10, 35) + "-0" + rand.Next(1, 9) + "-" + rand.Next(10, 28),
                                death = "19" + rand.Next(50, 99) + "-0" + rand.Next(1, 9) + "-" + rand.Next(10, 28)
                            };
                            authors.Add(author.to_string());
                        }
                    }
                }
            //}
            return authors; //10 00
        }
        static List<string> get_books()
        {
            List<int> languages_id = get_records_id("languages", 10);
            List<int> authors_id = get_records_id("authors", 100);

            var books = new List<string>();
            int numbers = 10000;
            Random rand = new Random();
            for (int i = 0; i < numbers; i++)
            {
                var book = new Book
                {
                    title = "Книга" + (i + 1),
                    language_id = languages_id.ElementAt(rand.Next(0, languages_id.Count - 1)),
                    authors = new List<int>()
                };

                for (int j = 0; j < rand.Next(1, 5); j++)
                {
                    book.authors.Add(authors_id.ElementAt(rand.Next(0, authors_id.Count - 1)));
                }
                books.Add(book.to_string());
            }
            return books;
        }
        static List<string> get_shops()
        {
            List<int> districts = get_records_id("districts", 10);
            List<int> types = get_records_id("types", 10);
            var shops = new List<string>();
            int numbers = 100;
            var rand = new Random();
            for (int i = 0; i < numbers; i++)
            {
                var shop = new Shop
                {
                    number_shop = "Магазин" + (i + 1),
                    district_id = districts.ElementAt(rand.Next(0, districts.Count - 1)),
                    year_open = rand.Next(1935, 1999),
                    type_id = types.ElementAt(rand.Next(0, types.Count - 1))
                };
                shops.Add(shop.to_string());
            }
            return shops;
        }
        static List<string> get_publishes()
        {
            List<int> cities = get_records_id("cities", 10);
            var publishes = new List<string>();
            int numbers = 1000;
            var rand = new Random();
            for (int i = 0; i < numbers; i++)
            {
                var publish = new Publish
                {
                    name = "Издательство" + (i + 1),
                    city_id = cities.ElementAt(rand.Next(0, cities.Count - 1)),
                    year_open = rand.Next(1935, 1999),
                    phone = "38071" + rand.Next(10, 99) + rand.Next(10, 99) + rand.Next(100, 999)
                };
                publishes.Add(publish.to_string());
            }
            return publishes;
        }

        static List<string> get_publish_books()
        {
            List<int> books = get_records_id("books", 1000);
            List<int> publishes = get_records_id("publishes", 100);
            var publish_books = new List<string>();
            int numbers = 10000;
            var rand = new Random();
            for (int i = 0; i < numbers; i++)
            {
                var publish_book = new Publish_Book
                {
                    book_id = books.ElementAt(rand.Next(0, books.Count - 1)),
                    publish_id = publishes.ElementAt(rand.Next(0, publishes.Count - 1)),
                    year_publish = rand.Next(2000, 2010)
                };
                publish_books.Add(publish_book.to_string());
            }
            return publish_books;
        }

        static List<string> get_shop_books()
        {
            List<int> publish_books = get_records_id("publish_books", 1000);
            List<int> shops = get_records_id("shops", 100);
            var shop_books = new List<string>();
            int numbers = 10000;
            var rand = new Random();
            for (int i = 0; i < numbers; i++)
            {
                var shop_book = new Shop_Book
                {
                    shop_id = shops.ElementAt(rand.Next(0, shops.Count - 1)),
                    publish_book_id = publish_books.ElementAt(rand.Next(0, publish_books.Count - 1)),
                    price = rand.Next(50, 1000),
                    count = rand.Next(10, 5000),
                    date_come = rand.Next(2011, 2020) + "-0" + rand.Next(1, 9) + "-" + rand.Next(10, 28)
                };
                shop_books.Add(shop_book.to_string());
            }
            return shop_books;
        }
    }

    struct Author
    {
        public static string parameters = "name, surname, patronymic, country_id, birthday, death";
        public string name;
        public string surname;
        public string patronage;
        public int country_id;
        public string birthday;
        public string death;
        public string to_string()
        {
            return $"'{name}', '{surname}', '{patronage}', {country_id}, '{birthday}', '{death}'";
        }
    }
    struct Publish
    {
        public static string parameters = "name, city_id, year_open, phone";
        public string name;
        public int year_open;
        public int city_id;
        public string phone;
        public string to_string()
        {
            return $"'{name}', {city_id}, {year_open}, {phone}";
        }
    }
    struct Shop
    {
        public static string parameters = "shop_number, district_id, type_id, year_open";
        public string number_shop;
        public int district_id;
        public int type_id;
        public int year_open;
        public string to_string()
        {
            return $"'{number_shop}', {district_id}, {type_id}, {year_open}";
        }
    }
    struct Book
    {
        public static string parameters = "name, language_id, authors";

        public string title;
        public int language_id;
        public List<int> authors;

        private string get_authors()
        {
            string authors_id = string.Empty;
            foreach (var author_id in authors)
            {
                authors_id += author_id + ",";
            }
            return authors_id.Substring(0, authors_id.Length - 1);
        }
        public string to_string()
        {
            return $"'{title}', {language_id}, ARRAY[{get_authors()}]";
        }

    }
    struct Shop_Book
    {
        public static string parameters = "shop_id, publish_book_id, price, count, date_come";
        public int shop_id;
        public int publish_book_id;
        public int price;
        public int count;
        public string date_come;
        public string to_string()
        {
            return $"{shop_id}, {publish_book_id}, {price}, {count}, '{date_come}'";
        }
    }
    struct Publish_Book
    {
        public static string parameters = "book_id, publish_id, year_publish";
        public int book_id;
        public int publish_id;
        public int year_publish;
        public string to_string()
        {
            return $"{book_id}, {publish_id}, {year_publish}";
        }
    }
}
