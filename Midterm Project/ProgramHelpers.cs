namespace Midterm_Project
{
    internal static class ProgramHelpers
    {
        internal static decimal CollectBaggageData()
        {
            Console.Write("Do you have bags to check? (yes/no): ");
            string? hasBags = Console.ReadLine();
            decimal totalBaggage = 0m;

            if (!string.IsNullOrWhiteSpace(hasBags) && hasBags.Trim().ToLowerInvariant() == "yes")
            {
                Console.Write("How many bags do you want to check? ");
                string? bagsInput = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(bagsInput) && int.TryParse(bagsInput, out int numberOfBags))
                {
                    totalBaggage = numberOfBags * 25m;
                }
                else
                {
                    Console.WriteLine("Invalid input. No bags will be checked.");
                }
            }

            return totalBaggage;
        }

        internal static decimal CollectSeatData()
        {
            Console.Write("Do you want to purchase seats? (yes/no): ");
            string? wantsSeatsInput = Console.ReadLine();
            string wantsSeats = wantsSeatsInput != null ? wantsSeatsInput.ToLowerInvariant() : string.Empty;
            decimal totalSeats = 0m;

            if (wantsSeats == "yes")
            {
                Console.Write("How many seats do you want to purchase? ");
                string? seatsInput = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(seatsInput) && int.TryParse(seatsInput, out int numberOfSeats))
                {
                    totalSeats = numberOfSeats * 30m;
                }
                else
                {
                    Console.WriteLine("Invalid input. No seats will be purchased.");
                }
            }

            return totalSeats;
        }
    }
}