using LibraryManagementSystem.Events;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Stratergies.LateFee;
using MassTransit;
using MediatR;

namespace LibraryManagementSystem.CQRS.BorrowRecords.Commands
{
    public class ReturnBookCommandHandler:IRequestHandler<ReturnBookCommand, ReturnBookResponseDto>
    {
        private readonly IBorrowRecordRepository _repository;
        private readonly LateFeeStratergyFactory _feestratergyFactory;
        private readonly IPublishEndpoint _publishEndpoint;

        public ReturnBookCommandHandler(IBorrowRecordRepository borrowRecordRepository, LateFeeStratergyFactory lateFeeStratergyFactory, IPublishEndpoint publishEndpoint)
        {
            _repository = borrowRecordRepository;
            _feestratergyFactory = lateFeeStratergyFactory;
            _publishEndpoint = publishEndpoint;
        }

        public async Task<ReturnBookResponseDto> Handle (
            ReturnBookCommand request,
            CancellationToken  cancellationToken
            )
        {
            //getting borrow record with member and book details

            var record = await _repository.GetByIdAsync(request.BorrowRecordId);
            if (record is null) throw new Exception("Borrow Record Not Found.");

            //check if already returned

            if (record.IsReturned) throw new Exception("Book Already Returned.");
            
            // need to update the return status

            record.IsReturned = true;
            record.ReturnDate = DateTime.Now;

            //calculate lateDays

            int allowedDays = 14;

            int daysLate = (DateTime.Now - record.BorrowDate).Days - allowedDays;

            if (daysLate < 0) daysLate = 0;

            //implementing stratergy pattern

            decimal lateFee = 0;

            if(daysLate > 0)
            {
                var stratergy = _feestratergyFactory.GetStratergy(record.Member!.MemberType);

                lateFee = stratergy.CalculateFee(daysLate);
            }

            //updating the copies
            record.Book!.AvailableCopies++;


            //save to db
            await _repository.UpdateAsync(record);

            await _publishEndpoint.Publish(new BookReturnedEvent { 
                BorrowRecordId = record.Id,
                BookTitle = record.Book.Title,
                MemberName = record.Member!.FullName,
                MemberEmail = record.Member!.Email,
                DaysLate = daysLate,
                IsLate = daysLate > 0,
                LateFee = lateFee,
                ReturnDate = record.ReturnDate!.Value,
            }, cancellationToken);

            //return response

            return new ReturnBookResponseDto
            {
                BorrowRecordId = record.Id,
                BookTitle = record.Book.Title,
                MemberName = record.Member!.FullName,
                MemberType = record.Member!.MemberType,
                DaysLate = daysLate,
                LateFee = lateFee,
                Message = daysLate > 0
                ? $"Book returned late! Late fee : {lateFee:C}"
                : "Book returned on time! no late fee."
            };
        }
    }
}
