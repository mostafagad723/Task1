namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Mostafa Gad 

            Console.WriteLine("Islam's Carpet Cleaning Service\n");
            // Tax rate
            const float TAX = 0.06f;


            Console.Write("Enter Number Of Small Carpet => ");
            int numberOfSmallCarpets = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();

            Console.Write("Enter Number Of Large Carpet => ");
            int numberOfLargeCarpets = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Price per small Carpet: $25");
            Console.WriteLine("Price per large Carpet: $35");

            // Calculate cost and taxAmount
            float cost = (numberOfSmallCarpets * 25) + (numberOfLargeCarpets * 35);
            float taxAmount = cost * TAX;
            Console.WriteLine($"Cost : {cost} $");
            Console.WriteLine($"TAX : {taxAmount} $");

            Console.WriteLine($"Total estimate : {cost + taxAmount}");
            Console.WriteLine("This estimate is valid for 30 days");
        }
    }
}
