namespace dotnet_tips_tricks;
internal class CancellationTokenDemo
{
    public static async Task DemoAsync()
    {
        CancellationTokenSource keyPressCancellationTokenSource = new(); 
        CancellationTokenSource timeOutCancellationTokenSource = new(TimeSpan.FromSeconds(10));

        CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(
            timeOutCancellationTokenSource.Token,
            keyPressCancellationTokenSource.Token);

        Task task = Task.Run(async () =>
        {
            do
            {
                Console.WriteLine(DateTime.Now.ToString("HH:mm:ss"));

                await Task.Delay(1000);
            } while (!cancellationTokenSource.IsCancellationRequested);
        });

        while (!cancellationTokenSource.Token.IsCancellationRequested)
        {
            if (Console.KeyAvailable)
            {
                keyPressCancellationTokenSource.Cancel();
            }
            else
            {
                await Task.Delay(100);
            }
        }

        await task;
    }
}
