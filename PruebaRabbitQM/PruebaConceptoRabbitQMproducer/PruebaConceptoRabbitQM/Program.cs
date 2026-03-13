using System;
using System.Text;
using  RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        //prueba con producer 

        var factory = new RabbitMQ.Client.ConnectionFactory() { HostName = "localhost" };

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

            channel.QueueDeclare(
                queue: "cola1",
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

        string message = "Hola desde C# y RabbitMQ mensaje enviado a cola 1";
        var body = Encoding.UTF8.GetBytes(message);

        channel.BasicPublish(
            exchange: "",
            routingKey: "cola1",
            basicProperties: null,
            body: body
        );


        Console.WriteLine("Mensaje enviado: " + message);
        Console.ReadLine();
    }
}