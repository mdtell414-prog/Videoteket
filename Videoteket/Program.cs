using MySqlConnector;

string connectorString = Environment.GetEnvironmentVariable("VIDEOTEK_CONNECTION") ?? throw new Exception("Database connection is missing.");

try
{
    using MySqlConnection connection = new MySqlConnection(connectorString);

    connection.Open();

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
            SearchMovie(connection);
        }
        else if (choice == "2")
        {
            ShowAllMovies(connection);
        }
        else if (choice == "3")
        {
            RentMovie(connection);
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
    Console.WriteLine(ex.Message);
}

static void SearchMovie(MySqlConnection connection)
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
        Console.WriteLine("Movie not found. ");
    }
}

static void ShowAllMovies(MySqlConnection connection)
{
    string query = "SELECT Id, Title, DailyPrice FROM Movie";

    using MySqlCommand command = new MySqlCommand(query, connection);

    using MySqlDataReader reader = command.ExecuteReader();

    Console.WriteLine("\nAll Movies:");

    while (reader.Read())
    {
        Console.WriteLine($"ID: {reader["Id"]} | " + $"Title: {reader["Title"]} | " + $"Price: {reader["DailyPrice"]} kr/day");
    }
}

static void RentMovie(MySqlConnection connection)
{
    Console.WriteLine("\n===== RENT A MOVIE =====");

    Console.Write("Enter Customer ID: ");
    string customerInput = Console.ReadLine() ?? "";

    Console.Write("Enter Copy Barcode: ");
    string barcode = Console.ReadLine() ?? "";

    Console.Write("Enter rental days (default 7): ");
    string daysInput = Console.ReadLine() ?? "";

    int rentalDays = 7;

    if (!string.IsNullOrWhiteSpace(daysInput))
    {
        if (!int.TryParse(daysInput, out rentalDays) || rentalDays <= 0)
        {
            Console.WriteLine("Invalid rental period.");
            return;
        }
    }

    if (!int.TryParse(customerInput, out int customerId))
    {
        Console.WriteLine("Invalid customer ID.");
        return;
    }

    string customerQuery = "SELECT Id FROM Customer WHERE Id = @CustomerId";

    using MySqlCommand customerCommand = new MySqlCommand(customerQuery, connection);

    customerCommand.Parameters.AddWithValue("@CustomerId", customerId);

    object customerResult = customerCommand.ExecuteScalar()!;

    if (customerResult == null)
    {
        Console.WriteLine("Customer not found!");
        return;
    }

    Console.WriteLine("Customer found!");

    string copyQuery = @"
        SELECT 
            `Copy`.`Id`,
            `Copy`.`Barcode`,
            `Copy`.`IsActive`,
            `Movie`.`Title`,
            `Movie`.`DailyPrice`
        FROM `Copy`
        JOIN `Movie` ON `Copy`.`MovieId` = `Movie`.`Id`
        WHERE `Copy`.`Barcode` = @Barcode
        AND `Copy`.`IsActive` = TRUE
        AND `Movie`.`IsDeleted` = FALSE";

    using MySqlCommand copyCommand = new MySqlCommand(copyQuery, connection);
    copyCommand.Parameters.AddWithValue("@Barcode", barcode);

    using MySqlDataReader copyReader = copyCommand.ExecuteReader();

    if (copyReader.Read())
    {
        Console.WriteLine("Copy found!");
        Console.WriteLine("Movie: " + copyReader["Title"]);
        Console.WriteLine("Daily price: " + copyReader["DailyPrice"] + " kr/day");
    }
    else
    {
        Console.WriteLine("Copy not found or inactive!");
        return;
    }
}