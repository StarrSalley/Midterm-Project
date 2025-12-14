namespace Midterm_Project
{
    internal partial class Program
    {
        private class FlightReservation
        {
            public FlightReservation()
            {
                Console.WriteLine("Welcome to Reynolds Airline Reservation System");

                // Collect user information
                Console.Write("Please enter your name: ");
                string? name = Console.ReadLine() ?? string.Empty;

                Console.Write("Please enter your address: ");
                string? address = Console.ReadLine() ?? string.Empty;

                Console.Write("Please enter your date of travel (MM/DD/YYYY): ");
                string? travelDate = Console.ReadLine() ?? string.Empty;

                // Collect baggage data
                decimal baggageTotal = CollectBaggageData();

                // Collect seat data
                decimal seatTotal = CollectSeatData();

                // Calculate totals
                decimal subtotal = baggageTotal + seatTotal;
                decimal tax = subtotal * 0.05m;
                decimal grandTotal = subtotal + tax;
                FlightReservationHelpers.

                                // Print receipt
                                PrintReceipt(name, address, travelDate, baggageTotal, seatTotal, subtotal, tax, grandTotal);
            }

            private static decimal CollectBaggageData()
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
                        totalBaggage = numberOfBags * 25;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Number of bags set to 0.");
                    }
                }
                return totalBaggage;
            }

            private static decimal CollectSeatData()
            {
                Console.Write("Do you want to purchase seats? (yes/no): ");
                string? wantsSeatsInput = Console.ReadLine();
                string wantsSeats = wantsSeatsInput != null ? wantsSeatsInput.ToLower() : string.Empty;
                decimal totalSeats = 0;

                if (wantsSeats == "yes")
                {
                    Console.Write("How many seats do you want to purchase? ");
                    var seatsInput = Console.ReadLine();
                    int numberOfSeats = 0;
                    if (!string.IsNullOrWhiteSpace(seatsInput) && int.TryParse(seatsInput, out numberOfSeats))
                    {
                        totalSeats = numberOfSeats * 30;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Number of seats set to 0.");
                    }
                }
                return totalSeats;
            }
        }

        internal static class FlightReservationHelpers
        {
            public static void PrintReceipt(string name, string address, string travelDate, decimal baggageTotal, decimal seatTotal, decimal subtotal, decimal tax, decimal grandTotal)
            {
                // Existing implementation here
            }
        }
    }
}
