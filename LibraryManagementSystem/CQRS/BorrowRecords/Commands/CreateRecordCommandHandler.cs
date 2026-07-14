using LibraryManagementSystem.Events;
using LibraryManagementSystem.Models.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using MassTransit;
using MediatR;

namespace LibraryManagementSystem.CQRS.BorrowRecords.Commands
{
    public class CreateRecordCommandHandler:IRequestHandler<CreateRecordCommand, BorrowRecord>
    {
        private readonly IBorrowRecordRepository _repository;
        private readonly IMemberRepository _memberRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IPublishEndpoint _publishEndpoint;

        public CreateRecordCommandHandler(IBorrowRecordRepository borrowRecordRepository, IMemberRepository memberRepository, IBookRepository bookRepository, IPublishEndpoint publishEndpoint)
        {
            _repository = borrowRecordRepository;
            _memberRepository = memberRepository;
            _bookRepository = bookRepository;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<BorrowRecord> Handle(
            CreateRecordCommand request,
            CancellationToken cancellationToken
            )
        {
            //saves to db first
            var record = new BorrowRecord
            {
                BookId = request.BookId,
                MemberId = request.MemberId,
                BorrowDate = request.BorrowDate,
                IsReturned = false,
            };

            var created = await _repository.CreateAsync(record);

            //get details for event

            var memeber = await _memberRepository.GetMemberById(request.MemberId);
            var book = await _bookRepository.GetBookById(request.BookId);

            //publish after db save

            await _publishEndpoint.Publish(new BookBorrowedEvent
            {
                BorrowRecordId = created.Id,
                BookId = book!.Id,
                BookTitle = book.Title,
                MemberId = memeber!.Id,
                MemberName = memeber.FullName,
                MemberEmail = memeber.Email,
                MemberType = memeber.MemberType,
                BorrowDate = created.BorrowDate,
            }, cancellationToken);


            return created;
        }
    }
}
