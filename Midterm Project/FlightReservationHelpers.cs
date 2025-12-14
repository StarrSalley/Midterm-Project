namespace Midterm_Project
{
    internal static class FlightReservationHelpers
    {

        private static void PrintReceipt(string name, string address, string travelDate, decimal baggageTotal, decimal seatTotal, decimal subtotal, decimal tax, decimal grandTotal)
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