using System;

namespace Midterm_Project.FlightReservation
{
    class Program
    {
        static void Main()
        {
            // Collect user information
            Console.WriteLine("Welcome to Reynolds Airline Reservation System");
            Console.Write("Please enter your name: ");
            string name = Console.ReadLine() ?? string.Empty;

            Console.Write("Please enter your address: ");
            string address = Console.ReadLine() ?? string.Empty;

            Console.Write("Please enter your date of travel (MM/DD/YYYY): ");
            string travelDate = Console.ReadLine() ?? string.Empty;

            // Collect baggage data
            decimal baggageTotal = CollectBaggageData();

            // Collect seat data
            decimal seatTotal = CollectSeatData();

            // Calculate totals
            decimal subtotal = baggageTotal + seatTotal;
            decimal tax = subtotal * 0.05m;
            decimal grandTotal = subtotal + tax;

            // Print receipt
            PrintReceipt(name, address, travelDate, baggageTotal, seatTotal, subtotal, tax, grandTotal);
        }

        static decimal CollectBaggageData()
        {
            Console.Write("Do you have bags to check? (yes/no): ");
            string? hasBagsInput = Console.ReadLine();
            string hasBags = hasBagsInput != null ? hasBagsInput.ToLower() : string.Empty;
            decimal totalBaggage = 0;

            if (hasBags == "yes")
            {
                Console.Write("How many bags do you want to check? ");
                string? bagsInput = Console.ReadLine();
                int numberOfBags = 0;
                if (!string.IsNullOrWhiteSpace(bagsInput) && int.TryParse(bagsInput, out numberOfBags))
                {
                    //Use a for loop to calculate baggage fees.
                    // Each bag costs $25. Prompting per bag allows future expansion (e.g., weight, oversize).
                    for (int i = 1; i <= numberOfBags; i++)
                    {
                        Console.Write($"Enter optional description for bag #{i} (press Enter to skip): ");
                        string? description = Console.ReadLine(); // read but not used now
                        totalBaggage += 25m;
                        Console.WriteLine($"Bag #{i} added: $25.00");
                    }

                }
                return totalBaggage;
            }
            else
            {
                return 0;
            }

        }

        static decimal CollectSeatData()
        {
            Console.Write("Do you want to purchase seats? (yes/no): ");
            string? wantsSeatsInput = Console.ReadLine();
            string wantsSeats = wantsSeatsInput != null ? wantsSeatsInput.ToLower() : string.Empty;
            decimal totalSeats = 0;

            if (wantsSeats == "yes")
            {
                Console.Write("How many seats do you want to purchase? ");
                string? seatInput = Console.ReadLine();
                int numberOfSeats = 0;
                if (!string.IsNullOrWhiteSpace(seatInput) && int.TryParse(seatInput, out numberOfSeats) && numberOfSeats > 0)
                {
                    // Use a while loop to process each seat individually.
                    int seatCounter = 1;
                    while (seatCounter <= numberOfSeats)
                    {
                        Console.Write($"Enter optional preference for seat #{seatCounter} (e.g., Aisle/Window - press Enter to skip): ");
                        string? preference = Console.ReadLine(); // read but not used now
                        totalSeats += 30m;
                        Console.WriteLine($"Seat #{seatCounter} added: $30.00");
                        seatCounter++;
                    }
                }
                return totalSeats;
            }
            else
            {
                return 0;
            }
        }

        static void PrintReceipt(string name, string address, string travelDate, decimal baggageTotal, decimal seatTotal, decimal subtotal, decimal tax, decimal grandTotal)
        {
            Console.WriteLine("\n*** Receipt for Flight Reservation ***");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Address: {address}");
            Console.WriteLine($"Date of Travel: {travelDate}");
            Console.WriteLine($"Baggage Total: ${baggageTotal:F2}");
            Console.WriteLine($"Seat Total: ${seatTotal:F2}");
            Console.WriteLine($"Subtotal: ${subtotal:F2}");
            Console.WriteLine($"Tax (5%): ${tax:F2}");
            Console.WriteLine($"Grand Total: ${grandTotal:F2}");
            Console.WriteLine("***************************************");
        }

    }
}
