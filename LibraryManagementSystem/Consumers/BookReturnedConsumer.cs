using LibraryManagementSystem.Events;
using MassTransit;

namespace LibraryManagementSystem.Consumers
{
    public class BookReturnedConsumer:IConsumer<BookReturnedEvent>
    {
        private readonly ILogger<BookReturnedConsumer> _logger;

        public BookReturnedConsumer(ILogger<BookReturnedConsumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<BookReturnedEvent> context)
        {
            var message = context.Message;

            try
            {
                if(message.IsLate)
                {
                    _logger.LogInformation(
                        "Sending late return notification to {Email} for {BookTitle}. Days late: {Days}, Fee:{Fee:C}",
                        message.MemberEmail,
                        message.BookTitle,
                        message.DaysLate,
                        message.LateFee
                        );
                }
                else
                {
                    _logger.LogInformation(
                        "Sending return confirmation to {Email} for {BookTitle}. Returned on time!.",
                        message.MemberEmail,
                        message.BookTitle
                        );
                }

                await context.Publish(new EmailSentEvent
                {
                    BorrowRecordId = message.BorrowRecordId,
                    MemberEmail = message.MemberEmail,
                    EmailType  = "Returned",
                    IsSuccess = true,
                    SentAt = DateTime.Now
                });
            }
            catch (Exception ex) {
                _logger.LogError(
                    "Failed to send return notification to {Email}. Error: {Error}",
                    message.MemberEmail,
                    ex.Message
                    );
                await context.Publish(new EmailSentEvent { 
                    BorrowRecordId = message.BorrowRecordId,
                    EmailType = "Returned",
                    IsSuccess = false,
                    MemberEmail= message.MemberEmail,
                    SentAt = DateTime.Now
                });
                throw;
            }
        }
    }
}
