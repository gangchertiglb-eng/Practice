using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace MusicStoreConsole
{
    internal class Program
    {
        private static void Main()
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();

            string connectionString =
                configuration.GetConnectionString("MusicStore");

            Console.WriteLine("1 - ADO.NET");
            Console.WriteLine("2 - Entity Framework");

            Console.Write("Выберите вариант: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                AdoNet(connectionString);
            }
            else if (choice == "2")
            {
                EntityFramework(connectionString);
            }
            else
            {
                Console.WriteLine("Неверный выбор.");
            }
        }

        private static void AdoNet(string connectionString)
        {
            Console.WriteLine();
            Console.WriteLine("CRUD через ADO.NET");
            Console.WriteLine("1 - Добавить");
            Console.WriteLine("2 - Показать всех");
            Console.WriteLine("3 - Изменить");
            Console.WriteLine("4 - Удалить");

            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            using var connection = new SqlConnection(connectionString);

            connection.Open();

            if (choice == "1")
            {
                Console.Write("Введите имя исполнителя: ");

                string artistName = Console.ReadLine();

                const string sql = """
                    INSERT INTO Artists (ArtistName)
                    VALUES (@ArtistName)
                    """;

                using var command = new SqlCommand(sql, connection);

                command.Parameters.AddWithValue("@ArtistName", artistName);

                command.ExecuteNonQuery();

                Console.WriteLine("Исполнитель добавлен.");
            }
            else if (choice == "2")
            {
                const string sql = """
                    SELECT ArtistID, ArtistName, ArtistGuid, CreatedAt
                    FROM Artists
                    """;

                using var command = new SqlCommand(sql, connection);

                using SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    Console.WriteLine(
                        $"ID: {reader["ArtistID"]}, " +
                        $"Имя: {reader["ArtistName"]}, " +
                        $"GUID: {reader["ArtistGuid"]}, " +
                        $"Дата: {reader["CreatedAt"]}");
                }
            }
            else if (choice == "3")
            {
                Console.Write("Введите ID исполнителя: ");

                int artistId = int.Parse(Console.ReadLine());

                Console.Write("Введите новое имя: ");

                string artistName = Console.ReadLine();

                const string sql = """
                    UPDATE Artists
                    SET ArtistName = @ArtistName
                    WHERE ArtistID = @ArtistId
                    """;

                using var command = new SqlCommand(sql, connection);

                command.Parameters.AddWithValue("@ArtistName", artistName);
                command.Parameters.AddWithValue("@ArtistId", artistId);

                command.ExecuteNonQuery();

                Console.WriteLine("Данные изменены.");
            }
            else if (choice == "4")
            {
                Console.Write("Введите ID исполнителя: ");

                int artistId = int.Parse(Console.ReadLine());

                const string sql = """
                    DELETE FROM Artists
                    WHERE ArtistID = @ArtistId
                    """;

                using var command = new SqlCommand(sql, connection);

                command.Parameters.AddWithValue("@ArtistId", artistId);

                command.ExecuteNonQuery();

                Console.WriteLine("Исполнитель удалён.");
            }
        }

        private static void EntityFramework(string connectionString)
        {
            using var context = new MusicStoreContext(connectionString);

            Console.WriteLine();
            Console.WriteLine("CRUD через Entity Framework");
            Console.WriteLine("1 - Добавить");
            Console.WriteLine("2 - Показать всех");
            Console.WriteLine("3 - Изменить");
            Console.WriteLine("4 - Удалить");

            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Введите имя исполнителя: ");

                string artistName = Console.ReadLine();

                var artist = new Artist
                {
                    ArtistName = artistName
                };

                context.Artists.Add(artist);

                context.SaveChanges();

                Console.WriteLine("Исполнитель добавлен.");
            }
            else if (choice == "2")
            {
                List<Artist> artists = context.Artists.ToList();

                foreach (Artist artist in artists)
                {
                    Console.WriteLine(
                        $"ID: {artist.ArtistId}, " +
                        $"Имя: {artist.ArtistName}, " +
                        $"GUID: {artist.ArtistGuid}, " +
                        $"Дата: {artist.CreatedAt}");
                }
            }
            else if (choice == "3")
            {
                Console.Write("Введите ID исполнителя: ");

                int artistId = int.Parse(Console.ReadLine());

                Artist artist = context.Artists.Find(artistId);

                if (artist == null)
                {
                    Console.WriteLine("Исполнитель не найден.");

                    return;
                }

                Console.Write("Введите новое имя: ");

                string artistName = Console.ReadLine();

                artist.ArtistName = artistName;

                context.SaveChanges();

                Console.WriteLine("Данные изменены.");
            }
            else if (choice == "4")
            {
                Console.Write("Введите ID исполнителя: ");

                int artistId = int.Parse(Console.ReadLine());

                Artist artist = context.Artists.Find(artistId);

                if (artist == null)
                {
                    Console.WriteLine("Исполнитель не найден.");

                    return;
                }

                context.Artists.Remove(artist);

                context.SaveChanges();

                Console.WriteLine("Исполнитель удалён.");
            }
        }
    }
}