namespace WorkerRabbitMQ.NET.Consumer
{
    public class Worker(ILogger<Worker> logger) : BackgroundService    {
        private readonly ILogger<Worker> _logger = logger;
        
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var customer = new ConsumerMessage();
            var received = customer.ReceiveMessage("RabbitMQ.NET");
            if (received != null) {
                _logger.LogInformation("Worker running at: {time}, Received message: {message}", DateTimeOffset.Now, received);
            }
            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}
