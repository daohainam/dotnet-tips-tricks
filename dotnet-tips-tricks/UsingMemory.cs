namespace dotnet_tips_tricks;
internal class UsingMemory
{
    public static void DemoMemory()
    {
        // Example of using Memory<T> to create a memory segment
        int[] numbers = { 1, 2, 3, 4, 5 };
        Memory<int> numberMemory = numbers.AsMemory(1, 3); // Memory segment from index 1 to 3
        foreach (var number in numberMemory.Span)
        {
            Console.WriteLine(number); // Outputs: 2, 3, 4
        }
    }

    public static async Task<ReadOnlyMemory<char>> GetHeaderValueAsync(ReadOnlyMemory<char> header)
    {
        int index = header.Span.IndexOf(':');
        if (index < 0)
        {
            return string.Empty.AsMemory();
        }
        ReadOnlyMemory<char> valueMemory = header.Slice(index + 1).TrimEnd(); // or header[(index + 1)..]

        Console.WriteLine($"Header Value: {valueMemory}");

        return await Task.FromResult(valueMemory);
    }

}
