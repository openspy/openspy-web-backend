using RabbitMQ.Client;

namespace CoreWeb.Database
{
    public interface IMQConnectionFactory
    {
        ConnectionFactory Get();
    }
}
