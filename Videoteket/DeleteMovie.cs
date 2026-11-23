using MySqlConnector;

public static class DeleteMovie
{
    public static void Run(MySqlConnection connection)
    {
        Console.Write("Enter Movie ID to remove from catalog: ");
        string input= Console.ReadLine()?? "";

        if(!int.TryParse(input, out int movieId))
        {
            Console.WriteLine("Invalid movie ID.");
            return;
        }
        string query= @"
        UPDATE Movie
        SET IsDeleted= TRUE
        WHERE ID =@Id
        AND IsDeleted = FALSE";

        using MySqlCommand command= new MySqlCommand(query, connection);
        command.Parameters.AddWithValue("@Id", movieId);

        int rowsAffected= command.ExecuteNonQuery();
        if (rowsAffected > 0)
        {
            Console.WriteLine("Movie removed from catalog");
        }
        else
        {
            Console.WriteLine("Movie not found or already removed");
        }
    } 
}