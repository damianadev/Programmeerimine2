using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace KooliProjekt.WebAPI.Controllers
{
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Ping")]
        public IActionResult Ping()
        {
            return Ok("Pong");
        }

        [HttpGet("AvailableCars")]
        public async Task<IActionResult> AvailableCars()
        {
            var query = new GetAvailableCarsQuery();

            var result = await _mediator.Send(query);

            return Ok(result);
        }

        [HttpGet("CarInformation")]
        public async Task<IActionResult> CarInformation([FromQuery] GetCarInformationQuery query)
        {
            if (query.Id <= 0)
            {
                return BadRequest();
            }

            var result = await _mediator.Send(query);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet("MyProfile")]
        public async Task<IActionResult> MyProfile()
        {
            var query = new GetMyProfileQuery();

            var result = await _mediator.Send(query);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPost("UpdateMyProfile")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateMyProfileCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpGet("MyReservations")]
        public async Task<IActionResult> MyReservations()
        {
            var query = new GetMyReservationsQuery();

            var result = await _mediator.Send(query);

            return Ok(result);
        }

        [HttpGet("MyReservationInformation")]
        public async Task<IActionResult> ReservationInformation([FromQuery] GetReservationInformationQuery query)
        {
            if (query.Id <= 0)
            {
                return BadRequest();
            }

            var result = await _mediator.Send(query);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpGet("MyReservationHistory")]
        public async Task<IActionResult> GetMyReservationHistory()
        {
            var query = new GetMyReservationHistoryQuery();

            var result = await _mediator.Send(query);

            return Ok(result);
        }

        [HttpPost("CreateMyReservation")]
        public async Task<IActionResult> CreateMyReservation([FromBody] CreateMyReservationCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpPost("CompleteMyReservation")]
        public async Task<IActionResult> CompleteMyReservation([FromBody] CompleteMyReservationCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpDelete("CancelMyReservation")]
        public async Task<IActionResult> CancelMyReservation([FromBody] CancelMyReservationCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }

        [HttpGet("MyInvoices")]
        public async Task<IActionResult> MyInvoices()
        {
            var query = new GetMyInvoicesQuery();
            var result = await _mediator.Send(query);

            return Ok(result);
        }

        [HttpGet("MyInvoiceInformation")]
        public async Task<IActionResult> MyInvoiceInformation([FromQuery] GetMyInvoiceInformationQuery query)
        {
            if (query.Id <= 0)
                return BadRequest();

            var result = await _mediator.Send(query);

            if (result == null)
                return NotFound();

            return Ok(result);
        }
    }
}
