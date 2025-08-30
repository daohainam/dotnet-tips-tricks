using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dotnet_tips_tricks;

internal class UsingStackAlloc
{
    public static void DemoStackAlloc()
    {
        Span<int> numbers = stackalloc int[1000];
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = i * 2; 
        }

        foreach (var number in numbers)
        {
            Console.WriteLine(number); 
        }

        Span<byte> byteArray = stackalloc byte[100];
        for (int i = 0; i < byteArray.Length; i++)
        {
            byteArray[i] = (byte)i;
        }
    }
}
