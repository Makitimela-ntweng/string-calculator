namespace Test2_StringCalculator 
{
    class Program
    {
        static void Main(string[] args)
        {
            var calculator = new StringCalculator();

            Console.WriteLine("Enter numbers:");
            var userInput = Console.ReadLine();

            try
            {
                var result = calculator.Add(userInput);
                Console.WriteLine($"Result: {result}");

            }
            catch (Exception ex) 
            {
                Console.WriteLine("Error: {ex.Message}");
            }
        }
    }
}