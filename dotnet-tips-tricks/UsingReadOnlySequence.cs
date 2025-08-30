using System.Buffers;

namespace dotnet_tips_tricks;

internal class UsingReadOnlySequence
{
    public static void DemoReadOnlySequence()
    {
        // Example of using ReadOnlySequence<T> to work with a sequence of data
        var array1 = new byte[] { 1, 2, 3 };
        var array2 = new byte[] { 4, 5, 6 };
        var array3 = new byte[] { 7, 8, 9 };

        var segment1 = new Segment<byte>(array1);
        var segment2 = new Segment<byte>(array2);
        var segment3 = new Segment<byte>(array3);

        segment1.SetNext(segment2);
        segment2.SetNext(segment3);

        var sequence = new ReadOnlySequence<byte>(segment1, 0, segment3, segment3.Memory.Length);

        foreach (var segment in sequence)
        {
            foreach (var item in segment.Span)
            {
                Console.WriteLine(item); // Outputs: 1, 2, 3, 4, 5
            }
        }
    }

    public class Segment<T> : ReadOnlySequenceSegment<T>
    {
        public Segment(ReadOnlyMemory<T> memory)
        {
            Memory = memory;
        }

        public void SetNext(Segment<T> next)
        {
            Next = next;
            next.RunningIndex = RunningIndex + Memory.Length;
        }
    }
}
