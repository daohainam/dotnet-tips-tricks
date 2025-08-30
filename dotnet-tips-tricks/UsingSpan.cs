namespace dotnet_tips_tricks;
internal class UsingSpan
{
    private static void PrintSpan(Span<int> span)
    {
        foreach (var item in span)
        {
            Console.WriteLine(item);
        }
    }

    public static void DemoSpan()
    {
        // Example of using Span<T> to work with a slice of an array
        int[] numbers = { 1, 2, 3, 4, 5 };
        Span<int> numberSpan1 = numbers.AsSpan(1, 3); // Slice from index 1 to 3
        PrintSpan(numberSpan1); // Outputs: 2, 3, 4
        numberSpan1[0] = 10;
        numberSpan1.Reverse(); // Reverse the span
        foreach (var number in numberSpan1)
        {
            Console.WriteLine(number); 
        }

        // Example of using new Span<T> 
        var numberSpan2 = new Span<int>(numbers, 1, 3); // Create a new Span from the array
        foreach (var number in numberSpan2)
        {
            Console.WriteLine(number); 
        }

        //int[] array = new int[3];
        //numbers.CopyTo(array, 1);
    }

    public static string GetHeaderValue(string header)
    {
        int index = header.IndexOf(':');
        if (index < 0)
        {
            return string.Empty; // Return empty string if header is not found
        }

        string value = header.Substring(index + 1).TrimEnd(); // or header[(index + 1)..].Trim();

        Console.WriteLine($"Header Value: {value}"); 
        
        return value;
    }

    public static ReadOnlySpan<char> GetHeaderValue(ReadOnlySpan<char> header)
    {
        int index = header.IndexOf(':');
        if (index < 0)
        {
            return [];
        }
        ReadOnlySpan<char> valueSpan = header.Slice(index + 1).TrimEnd(); // or header[(index + 1)..]
        
        Console.WriteLine($"Header Value: {valueSpan}"); 

        return valueSpan; 
    }

    /*
    public static async Task<ReadOnlySpan<char>> GetHeaderValueAsync(ReadOnlySpan<char> header)
    {
        int index = header.IndexOf(':');
        if (index < 0)
        {
            return [];
        }
        ReadOnlySpan<char> valueSpan = header.Slice(index + 1).Trim(); // or header[(index + 1)..]

        Console.WriteLine($"Header Value: {valueSpan}");

        return await Task.FromResult(valueSpan);
    }
    */
}
