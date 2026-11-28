using KooliProjekt.Application.Features.Cars;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System;
using System.IO;
using System.Threading.Tasks;

namespace KooliProjekt.WebAPI.Controllers
{
    public class CarsController : AdminApiControllerBase
    {
        private readonly IMediator _mediator;

        public CarsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("get/{id}")]
        public async Task<IActionResult> Get(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            var query = new GetCarQuery { Id = id };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpGet("list/{page}/{pageSize}")]
        public async Task<IActionResult> List(int page, int pageSize)
        {
            var query = new ListCarQuery
            {
                Page = page,
                PageSize = pageSize
            };
            var result = await _mediator.Send(query);

            return Result(result);
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] SaveCarCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpDelete("delete")]
        public async Task<IActionResult> Delete([FromBody] DeleteCarCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpPost("AddFile")]
        public async Task<IActionResult> AddFile(int id, IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName);
            var fileName = Guid.NewGuid().ToString() + extension;
            using var inputStream = file.OpenReadStream();

            var command = new AddCarFileCommand();
            command.Id = id;
            command.FileName = fileName;
            command.InputStream = inputStream;

            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpDelete("DeleteFile")]
        public async Task<IActionResult> DeleteFile(int id, string fileName)
        {
            var command = new DeleteCarFileCommand();
            command.Id = id;
            command.FileName = fileName;

            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpGet("GetFile")]
        public async Task<IActionResult> GetFile(int id, string fileName)
        {
            var command = new GetCarFileCommand();
            command.Id = id;
            command.FileName = fileName;

            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpGet("ListFiles")]
        public async Task<IActionResult> ListFiles(int id)
        {
            var query = new ListCarFileQuery();
            query.Id = id;

            var result = await _mediator.Send(query);

            return await Result(result);
        }
    }
}
