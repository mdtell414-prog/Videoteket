
using MySqlConnector;

namespace Videoteket.Services
{
    public class RentalService
    {
        public static void RentMovie(MySqlConnection connection)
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

            object? customerResult = customerCommand.ExecuteScalar(); if (customerResult == null) { Console.WriteLine("Customer not found!"); return; }
            Console.WriteLine("Customer found!"); string copyQuery = @" SELECT `Copy`.`Id`, `Copy`.`Barcode`, `Copy`.`IsActive`, `Movie`.`Title`, `Movie`.`DailyPrice` FROM `Copy` JOIN `Movie` ON `Copy`.`MovieId` = `Movie`.`Id` WHERE `Copy`.`Barcode` = @Barcode AND `Copy`.`IsActive` = TRUE AND `Movie`.`IsDeleted` = FALSE"; using MySqlCommand copyCommand = new MySqlCommand(copyQuery, connection); copyCommand.Parameters.AddWithValue("@Barcode", barcode); using MySqlDataReader copyReader = copyCommand.ExecuteReader(); if (copyReader.Read()) { Console.WriteLine("Copy found!"); Console.WriteLine("Movie: " + copyReader["Title"]); Console.WriteLine("Daily price: " + copyReader["DailyPrice"] + " kr/day"); } else { Console.WriteLine("Copy not found or inactive!"); return; }
        }
    }
}