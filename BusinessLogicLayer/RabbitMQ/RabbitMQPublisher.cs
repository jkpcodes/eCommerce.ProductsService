using Microsoft.Extensions.Configuration;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace eCommerce.ProductsMicroservice.BusinessLogicLayer.RabbitMQ;

public class RabbitMQPublisher : IRabbitMQPublisher, IAsyncDisposable
{
    private readonly IConfiguration _configuration;
    private readonly IConnection _connection;
    private IChannel? _channel;

    public RabbitMQPublisher(IConfiguration configuration)
    {
        _configuration = configuration;

        string hostName = _configuration["RABBITMQ_HOST"]!;
        string hostPort = _configuration["RABBITMQ_PORT"]!;
        string hostUser = _configuration["RABBITMQ_USER"]!;
        string hostPassword = _configuration["RABBITMQ_PASSWORD"]!;

        // Initialize RabbitMQ connection
        ConnectionFactory connectionFactory = new ConnectionFactory()
        {
            HostName = hostName,
            Port = int.Parse(hostPort),
            UserName = hostUser,
            Password = hostPassword
        };

        _connection = connectionFactory
            .CreateConnectionAsync()
            .GetAwaiter()
            .GetResult();
    }

    public async ValueTask DisposeAsync()
    {
        await _channel?.CloseAsync();
        _connection.Dispose();
    }

    public async Task Publish<T>(Dictionary<string, object> headers, T message)
    {
        _channel = _channel ?? await _connection.CreateChannelAsync();

        var messageJson = JsonSerializer.Serialize(message);
        byte[] messageBodyInBytes = Encoding.UTF8.GetBytes(messageJson);
        string exchangeName = _configuration["RABBITMQ_PRODUCTS_EXCHANGE"]!;

        // Using headers exchange type
        var props = new BasicProperties();
        props.Headers = headers;

        // Create Exchange if it doesn't exist
        await _channel.ExchangeDeclareAsync(
            exchange: exchangeName,
            type: ExchangeType.Headers,
            durable: true // Ensure the exchange survives broker restarts
        );

        // Publish message
        await _channel.BasicPublishAsync(exchangeName, routingKey: string.Empty,
            mandatory: true, props, body: messageBodyInBytes);
    }
}
