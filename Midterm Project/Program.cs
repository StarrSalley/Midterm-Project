using System;
using System.Globalization;

namespace Midterm_Project.FlightReservation
{
    internal class Program
    {
        // SINGLE entry point
        private static void Main()
        {
            Run();
        }

        // Extracted runnable logic so the file can be compiled without being an entry-point.
        private static void Run()
        {
            Console.Title = "Reynolds Airline – Flight Reservation";
            Console.ForegroundColor = ConsoleColor.Black;

            Console.WriteLine(" Welcome to Reynolds Airline ");
            Console.ResetColor();
            Console.WriteLine();

            // 1) Collect user information
            string name = PromptNonEmpty("Please enter your name: ");
            string address = PromptNonEmpty("Please enter your address: ");
            DateTime travelDate = PromptDate("Please enter your date of travel (MM/DD/YYYY): ");

            // 2) Collect baggage data (uses switch + if/else)
            decimal baggageTotal = CollectBaggageData();

            // 3) Collect seat data (uses if/else; switch also fine)
            decimal seatTotal = CollectSeatData();

            // 4) Calculate totals
            decimal subtotal = baggageTotal + seatTotal;
            decimal tax = Math.Round(subtotal * 0.05m, 2);
            decimal grandTotal = subtotal + tax;

            // 5) Print receipt
            PrintReceipt(name, address, travelDate, baggageTotal, seatTotal, subtotal, tax, grandTotal);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Thank you for choosing Reynolds Airline! Safe travels.");
            Console.ResetColor();

            Console.WriteLine();
            Console.Write("Press any key to exit...");
            Console.ReadKey(true);
        }

        // ------------------- Methods -------------------

        /// <summary>
        /// Collects baggage data and returns the total cost at $25/bag.
        /// Demonstrates a switch for yes/no + if/else for zero/non-zero.
        /// </summary>
        private static decimal CollectBaggageData()
        {
            const decimal BAG_PRICE = 25m;

            Console.Write("Do you have bags to check? (yes/no): ");
            string response = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

            switch (response)
            {
                case "yes":
                case "y":
                    int numberOfBags = PromptInt("How many bags do you want to check? ", min: 0);

                    if (numberOfBags == 0)
                    {
                        Console.WriteLine("No checked bags selected.");
                        return 0m;
                    }

                    decimal totalBaggage = 0m;

                    // For-loop per bag (future-friendly: could add weight/oversize later)
                    for (int i = 1; i <= numberOfBags; i++)
                    {
                        Console.Write($"Enter optional description for bag #{i} (press Enter to skip): ");
                        _ = Console.ReadLine(); // read but not used now
                        totalBaggage += BAG_PRICE;
                        Console.WriteLine($"Bag #{i} added: {BAG_PRICE.ToString("C", CultureInfo.CurrentCulture)}");
                    }

                    Console.WriteLine($"Baggage total: {totalBaggage.ToString("C", CultureInfo.CurrentCulture)}");
                    return totalBaggage;

                case "no":
                case "n":
                    Console.WriteLine("No checked bags selected.");
                    return 0m;

                default:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Invalid response. Assuming no checked bags.");
                    Console.ResetColor();
                    return 0m;
            }
        }

        /// <summary>
        /// Collects seat data and returns total cost at $30/seat.
        /// Demonstrates if/else; you could swap to switch if preferred.
        /// </summary>
        private static decimal CollectSeatData()
        {
            const decimal SEAT_PRICE = 30m;

            Console.Write("Do you want to purchase seats? (yes/no): ");
            string response = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

            if (response == "yes" || response == "y")
            {
                int numberOfSeats = PromptInt("How many seats do you want to purchase? ", min: 0);

                if (numberOfSeats == 0)
                {
                    Console.WriteLine("No seats selected.");
                    return 0m;
                }

                decimal totalSeats = 0m;
                int seatCounter = 1;

                // While-loop per seat
                while (seatCounter <= numberOfSeats)
                {
                    Console.Write($"Enter optional preference for seat #{seatCounter} (Aisle/Window – press Enter to skip): ");
                    _ = Console.ReadLine(); // read but not used now
                    totalSeats += SEAT_PRICE;
                    Console.WriteLine($"Seat #{seatCounter} added: {SEAT_PRICE.ToString("C", CultureInfo.CurrentCulture)}");
                    seatCounter++;
                }

                Console.WriteLine($"Seat total: {totalSeats.ToString("C", CultureInfo.CurrentCulture)}");
                return totalSeats;
            }
            else if (response == "no" || response == "n")
            {
                Console.WriteLine("No paid seat reservations selected.");
                return 0m;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid response. Assuming no paid seat reservations.");
                Console.ResetColor();
                return 0m;
            }
        }

        /// <summary>
        /// Prints formatted receipt with currency, subtotal, tax 5%, grand total.
        /// </summary>
        private static void PrintReceipt(
            string name,
            string address,
            DateTime travelDate,
            decimal baggageTotal,
            decimal seatTotal,
            decimal subtotal,
            decimal tax,
            decimal grandTotal)
        {
            string currency(decimal d) => d.ToString("C", CultureInfo.CurrentCulture);

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("*******************************************************");
            Console.WriteLine("***            REYNOLDS AIRLINE – RECEIPT           ***");
            Console.WriteLine("*******************************************************");
            Console.ResetColor();

            Console.WriteLine($"Name:          {name}");
            Console.WriteLine($"Address:       {address}");
            Console.WriteLine($"Date of Travel:{travelDate:MM/dd/yyyy}");
            Console.WriteLine("-------------------------------------------------------");
            Console.WriteLine($"Checked Baggage: {currency(baggageTotal)}");
            Console.WriteLine($"Seat Reservations: {currency(seatTotal)}");
            Console.WriteLine("-------------------------------------------------------");
            Console.WriteLine($"Subtotal:     {currency(subtotal)}");
            Console.WriteLine($"Tax (5%):     {currency(tax)}");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"GRAND TOTAL:  {currency(grandTotal)}");
            Console.ResetColor();
            Console.WriteLine("*******************************************************");
        }

        // ------------------- Input Utilities -------------------

        private static string PromptNonEmpty(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Input cannot be empty. Please try again.");
                Console.ResetColor();
            }
        }

        private static DateTime PromptDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (DateTime.TryParseExact(input ?? string.Empty,
                                           new[] { "MM/dd/yyyy", "M/d/yyyy", "MM/dd/yy" },
                                           CultureInfo.InvariantCulture,
                                           DateTimeStyles.None,
                                           out var dt))
                {
                    return dt;
                }

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Invalid date format. Try MM/DD/YYYY (e.g., 12/14/2025).");
                Console.ResetColor();
            }
        }

        private static int PromptInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"Please enter a whole number between {min} and {max}.");
                Console.ResetColor();
            }
        }
    }
}

