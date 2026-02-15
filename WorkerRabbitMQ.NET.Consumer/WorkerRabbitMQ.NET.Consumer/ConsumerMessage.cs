using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace WorkerRabbitMQ.NET.Consumer
{
    public class ConsumerMessage
    {
        public async Task ReceiveMessage(string queueName)
        {
            var factory = new ConnectionFactory() { HostName = "localhost" };
            var connection = await factory.CreateConnectionAsync();
            var channel = await connection.CreateChannelAsync();
            {
                await channel.QueueDeclareAsync(
                     queue: queueName,
                     durable: false,
                     exclusive: false,
                     autoDelete: false,
                     arguments: null);
                var consumer = new AsyncEventingBasicConsumer(channel);

                consumer.ReceivedAsync += async (model, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var receivedMessage = Encoding.UTF8.GetString(body);
                    Console.WriteLine(" [x] Received {0}", receivedMessage);
                };
                await channel.BasicConsumeAsync(
                    queue: queueName,
                    autoAck: true,
                    consumer: consumer);

                Console.WriteLine("Waiting for messages...");
                Console.ReadLine(); 
            }
        }
    }
}
