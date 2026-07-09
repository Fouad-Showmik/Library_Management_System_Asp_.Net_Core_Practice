using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.Entities;
using LibraryManagementSystem.Repositories.Interfaces;
using LibraryManagementSystem.Stratergies.LateFee;
using MediatR;

namespace LibraryManagementSystem.CQRS.BorrowRecords.Commands
{
    public class ReturnBookCommandController:IRequestHandler<ReturnBookCommand, ReturnBookResponseDto>
    {
        private readonly IBorrowRecordRepository _repository;
        private readonly LateFeeStratergyFactory _feestratergyFactory;

        public ReturnBookCommandController(IBorrowRecordRepository borrowRecordRepository, LateFeeStratergyFactory lateFeeStratergyFactory)
        {
            _repository = borrowRecordRepository;
            _feestratergyFactory = lateFeeStratergyFactory;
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

            await _repository.UpdateAsync(record);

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
