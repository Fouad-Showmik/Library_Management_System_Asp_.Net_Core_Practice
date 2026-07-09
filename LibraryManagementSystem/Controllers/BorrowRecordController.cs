using LibraryManagementSystem.CQRS.Books.Commands;
using LibraryManagementSystem.CQRS.BorrowRecords.Commands;
using LibraryManagementSystem.CQRS.BorrowRecords.Queries;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.Entities;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    [Route("api/borrowRecord")]
    [ApiController]
    public class BorrowRecordController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BorrowRecordController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var res = await _mediator.Send(new GetAllRecordQuery());
            return Ok(res);
        }

        [HttpGet]
        [Route("{id:int}")]

        public async Task<IActionResult> GetByID(int id)
        {
            var res = await _mediator.Send(new GetRecordByIdQuery(id));
            if (res is null) return NotFound();
            return Ok(res);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateRecordCommand command)
        {
            var res = await _mediator.Send(command);
            return Ok(res);
        }

        [HttpPut]
        [Route("{id:int}")]

        public async Task<IActionResult> Update(int id, UpdateRecordCommand command)
        {
            command.Id = id;
            var res = await _mediator.Send(command);
            if(res is null) return NotFound();
            return Ok(res);
        }

        [HttpDelete]
        [Route("{id:int}")]

        public async Task<IActionResult> Delete(int id)
        {
            var res = await _mediator.Send(new DeleteRecordCommand(id));
            if(res is null) return NotFound();
            return Ok(res);
        }

        [HttpPut]
        [Route("{id:int}/return")]

        public async Task<IActionResult> ReturnBook(int id)
        {
            var result = await _mediator.Send(new ReturnBookCommand(id));
            if (result is null) return NotFound();
            return Ok(result);
        }
    }
}
