using LibraryManagementSystem.Events;
using MassTransit;

namespace LibraryManagementSystem.Consumers
{
    public class EmailSentConsumer : IConsumer<EmailSentEvent>
    {
        private readonly ILogger<EmailSentConsumer> _logger;

        public EmailSentConsumer(ILogger<EmailSentConsumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<EmailSentEvent> context)
        {
            var message = context.Message;
            if (message.IsSuccess)
            {
                _logger.LogInformation(
                    "Email confirmed! BorrowRecord: {Id}, Type: {EmailType}, Sent to: {Email}, at {Time}",
                    message.BorrowRecordId,
                    message.EmailType,
                    message.MemberEmail,
                    message.SentAt
                    );
            }
            else
            {
                _logger.LogWarning(
                    "Email failed! BorrowRecordId: {Id}, Type: {Type}, For: {Email}.",
                    message.BorrowRecordId,
                    message.EmailType,
                    message.MemberEmail
                    );
            }

            await Task.CompletedTask;
        }
    }
}
