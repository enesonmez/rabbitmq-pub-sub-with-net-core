using System.Text;
using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;

var factory = new ConnectionFactory();
factory.Uri = new Uri(GetRabbitMqConnectionString());

await using var connection = await factory.CreateConnectionAsync();

await using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(
    queue: "hello-queue",
    durable: true,
    exclusive: false,
    autoDelete: false);
    
while (true)
{
    Console.Write(" Write [q] to exit.\n [x] Your message: ");
    var input = Console.ReadLine();
    if (input == "q") break;
    if (!string.IsNullOrEmpty(input))
    {
        var messageBody = Encoding.UTF8.GetBytes(input);
        await channel.BasicPublishAsync(exchange:string.Empty,routingKey:"hello-queue",body:messageBody);
        Console.WriteLine($" [x] Sent {input}");
    }
}
return;

string GetRabbitMqConnectionString()
{
    var builder = new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory()) // Dosyanın olduğu yeri bul
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

    IConfiguration config = builder.Build();
    
    return config.GetConnectionString("RabbitMQ") ?? string.Empty;
}
