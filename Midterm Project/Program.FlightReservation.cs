namespace Midterm_Project
{
    internal partial class Program
    {
        class FlightReservation
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Welcome to Reynolds Airline Reservation System");

                // Collect user information
                Console.Write("Please enter your name: ");
                string name = Console.ReadLine();

                Console.Write("Please enter your address: ");
                string address = Console.ReadLine();

                Console.Write("Please enter your date of travel (MM/DD/YYYY): ");
                string travelDate = Console.ReadLine();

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
                string hasBags = Console.ReadLine().ToLower();
                decimal totalBaggage = 0;

                if (hasBags == "yes")
                {
                    Console.Write("How many bags do you want to check? ");
                    int numberOfBags = int.Parse(Console.ReadLine());
                    totalBaggage = numberOfBags * 25;
                }
                return totalBaggage;
            }

            static decimal CollectSeatData()
            {
                Console.Write("Do you want to purchase seats? (yes/no): ");
                string wantsSeats = Console.ReadLine().ToLower();
                decimal totalSeats = 0;

                if (wantsSeats == "yes")
                {
                    Console.Write("How many seats do you want to purchase? ");
                    int numberOfSeats = int.Parse(Console.ReadLine());
                    totalSeats = numberOfSeats * 30;
                }
                return totalSeats;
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
}
