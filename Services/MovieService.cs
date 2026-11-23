
using MySqlConnector;

namespace Videoteket.Services
{
    public class MovieService
    {
        public static void SearchMovie(MySqlConnection connection)
        {
            Console.Write("Enter movie title: ");
            string movieTitle = Console.ReadLine() ?? "";

            string query = "SELECT Id, Title, DailyPrice FROM Movie WHERE Title LIKE @Title";

            using MySqlCommand command = new MySqlCommand(query, connection);
            command.Parameters.AddWithValue("@Title", $"%{movieTitle}%");

            using MySqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                Console.WriteLine("Movie found!");
                Console.WriteLine("ID: " + reader["Id"]);
                Console.WriteLine("Title: " + reader["Title"]);
                Console.WriteLine("Price: " + reader["DailyPrice"] + " kr/day");
            }
            else
            {
                Console.WriteLine("Movie not found.");
            }
        }

        public static void ShowAllMovies(MySqlConnection connection)
        {
            string query = "SELECT Id, Title, DailyPrice FROM Movie";

            using MySqlCommand command = new MySqlCommand(query, connection);
            using MySqlDataReader reader = command.ExecuteReader(); Console.WriteLine("\nAll Movies:"); while (reader.Read()) { Console.WriteLine($"ID: {reader["Id"]} | Title: {reader["Title"]} | Price: {reader["DailyPrice"]} kr/day"); }
        }
    }
}