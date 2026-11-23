
using MySqlConnector;
using Videoteket.Services;

string connectorString =
Environment.GetEnvironmentVariable("VIDEOTEKET_CONNECTION")
?? throw new Exception("Database connection is missing.");

Console.WriteLine($"Connection variable length: {connectorString.Length}");

try
{
    using MySqlConnection connection = new MySqlConnection(connectorString);

    connection.OpenAsync().GetAwaiter().GetResult();

    bool running = true;

    while (running)
    {
        Console.WriteLine("===== VIDEOTEKET =====");
        Console.WriteLine("1. Search for a movie");
        Console.WriteLine("2. Show all movies");
        Console.WriteLine("3. Rent a movie");
        Console.WriteLine("4. Show overdue rentals");
        Console.WriteLine("5. Remove a movie from catalog");
        Console.WriteLine("6. Exit");
        Console.Write("Choose an option: ");

        string choice = Console.ReadLine() ?? "";

        if (choice == "1")
        {
            MovieService.SearchMovie(connection);
        }
        else if (choice == "2")
        {
            MovieService.ShowAllMovies(connection);
        }
        else if (choice == "3")
        {
            RentalService.RentMovie(connection);
        }
        else if (choice == "4")
        {
           OverdueRentals.Show(connection);
        }
        else if(choice== "5")
        {
            DeleteMovie.Run(connection);
        }
        else if (choice == "6")
        {
            Console.WriteLine("Goodbye!");
            running = false;
        }
        else
        {
            Console.WriteLine("Invalid option.");
        }
    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.ToString());
}