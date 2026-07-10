using LibraryManagementSystem.Events;
using MassTransit;

namespace LibraryManagementSystem.Consumers
{
    public class BookBorrowedConsumer:IConsumer<BookBorrowedEvent>
    {
        private readonly ILogger<BookBorrowedConsumer> _logger;

        public BookBorrowedConsumer(ILogger<BookBorrowedConsumer> logger)
        {
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<BookBorrowedEvent> context)
        {
            var message = context.Message;

            try
            {
                //simulate sending email
                _logger.LogInformation(
                    "Sending borrow confirmation to {Email} " +
                    "for book '{BookTitle}' borrowed on {Date}",
                    message.MemberEmail,
                    message.BookTitle,
                    message.BorrowDate
                    );

                //Notify that email was sent

                await context.Publish(new EmailSentEvent
                {
                    BorrowRecordId = message.BorrowRecordId,
                    MemberEmail = message.MemberEmail,
                    EmailType = "Borrowed",
                    IsSuccess = true,
                    SentAt = DateTime.Now
                });

                _logger.LogInformation(
                    "Borrow confirmation sent successfully to {Email}", message.MemberEmail);
            }

            catch (Exception ex)
            {
                _logger.LogInformation("Failed to send borrow confirmation to {Email}", message.MemberEmail);


                //published failed event
                await context.Publish(new EmailSentEvent
                {
                    BorrowRecordId = message.BorrowRecordId,
                    MemberEmail = message.MemberEmail,
                    EmailType = "Borrowed",
                    IsSuccess = false,
                    SentAt = DateTime.Now
                });
                throw; //rethrow so massTransit can retry the action
            }
        }
    }
}
