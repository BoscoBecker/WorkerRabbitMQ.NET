namespace WorkerRabbitMQ.NET.Publisher
{
    public class Worker(ILogger<Worker> logger) : BackgroundService
    {
        private readonly ILogger<Worker> _logger = logger;
        private readonly List<string> list = ["Hello", "World", "From", "Worker", "RabbitMQ", "Consumer"];

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var pub = new PublishMessage();
            while (!stoppingToken.IsCancellationRequested)
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    while (list.Count > 0)
                    {
                        var message = list[0];
                        _logger.LogInformation("Worker running at: {time}, Send message: {message}", DateTimeOffset.Now, message);

                        var result = pub.SendMessage(message);
                        _logger.LogInformation("RabbitMq result at: {result}", result);

                        list.RemoveAt(0);
                        await Task.Delay(10000, stoppingToken);
                    }
                }
            }
        }
    }
}
