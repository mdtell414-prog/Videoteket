using System.Net.Mail;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using MySqlConnector;

public static class OverdueRentals
{
    public static void Show(MySqlConnection connection)
    {
        string query= @" SELECT c.FName, c.LName, c.PhoneNumber, m.Title, r.DueDate
        FROM Rental r
        JOIN Customer c on r.CustomerId= c.Id
        JOIN `Copy` cp on r.CopyId= cp.Id
        JOIN Movie m on cp.MovieId= m.Id
        WHERE r.ReturnDate IS NULL AND DATE(r.DueDate)< CURDATE()";

        using MySqlCommand command= new MySqlCommand(query, connection);
        using MySqlDataReader reader= command.ExecuteReader();

        Console.WriteLine("\nOverdue rentals");
        bool found = false;

        while (reader.Read())
        {
            found= true;
           Console.WriteLine($"{reader["FName"]} {reader["LName"]} | "+
             $"Phone: {reader["PhoneNumber"]} |" +
            $"Movie: {reader["Title"]} |" +
             $"Due: {reader.GetDateTime("DueDate"):yyyy-MM-dd}");
        }
        if (!found)
        {
            Console.WriteLine("No overdue rentals");
        }
    }
}