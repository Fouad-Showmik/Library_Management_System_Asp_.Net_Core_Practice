using LibraryManagementSystem.Consumers;
using MassTransit;

namespace LibraryManagementSystem.Extensions
{
    public static class MassTransitExtensions
    {
        public static IServiceCollection AddMessaging(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddMassTransit(x =>
            {
                //register all consumers
                x.AddConsumer<BookBorrowedConsumer>();
                x.AddConsumer<BookReturnedConsumer>();
                x.AddConsumer<EmailSentConsumer>();
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(configuration["RabbitMQ:Host"], "/", h =>
                    {
                        h.Username(configuration["RabbitMQ:Username"]!);
                        h.Password(configuration["RabbitMQ:Password"]!);
                    });

                    cfg.ReceiveEndpoint("book-borrowed-queue", e =>
                    {
                        e.UseMessageRetry(r => r.Intervals(
                            TimeSpan.FromSeconds(5),
                            TimeSpan.FromSeconds(15),
                            TimeSpan.FromSeconds(30)
                        ));
                        e.ConfigureConsumer<BookBorrowedConsumer>(context);
                    });

                    cfg.ReceiveEndpoint("book-returned-queue", e =>
                    {
                        e.UseMessageRetry(r => r.Intervals(
                            TimeSpan.FromSeconds(5),
                            TimeSpan.FromSeconds(15),
                            TimeSpan.FromSeconds(30)
                        ));
                        e.ConfigureConsumer<BookReturnedConsumer>(context);
                    });

                    cfg.ReceiveEndpoint("email-sent-queue", e =>
                    {
                        e.UseMessageRetry(r => r.Intervals(
                            TimeSpan.FromSeconds(5),
                            TimeSpan.FromSeconds(15)
                        ));
                        e.ConfigureConsumer<EmailSentConsumer>(context);
                    });
                });
            });
            return services;
        }
    }
}
