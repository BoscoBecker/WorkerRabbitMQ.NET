using RabbitMQ.Client;
using System.Text;

namespace WorkerRabbitMQ.NET.Publisher
{
    public class PublishMessage
    {

        public async Task SendMessage(string message)
        {
            var factory = new ConnectionFactory() { HostName = "localhost" };
            var connection = await factory.CreateConnectionAsync();
            var channel = await connection.CreateChannelAsync();
            {
                await channel.QueueDeclareAsync(
                     queue: "RabbitMQ.NET",
                     durable: false,
                     exclusive: false,
                     autoDelete: false,
                     arguments: null);

                var body = Encoding.UTF8.GetBytes(message);

                await channel.BasicPublishAsync(
                    exchange: "",
                    routingKey: "RabbitMQ.NET",
                    body: body);

                Console.WriteLine(" [x] Sent {0}", message);
            }
        }
    }
}
