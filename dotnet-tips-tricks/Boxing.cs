namespace dotnet_tips_tricks
{
    internal class Boxing
    {
        public static void Main()
        {
            int number = 42;
            object boxedNumber = number; // Boxing
            Console.WriteLine($"Boxed Number: {boxedNumber}");

            int unboxedNumber = (int)boxedNumber; // Unboxing
            Console.WriteLine($"Unboxed Number: {unboxedNumber}");
        }
    }
}
