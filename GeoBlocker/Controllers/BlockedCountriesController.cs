using Application.Features.BlockedCountries.Commands.AddBlockedCountry;
using Application.Features.BlockedCountries.Commands.DeleteBlockedCountry;
using Application.Features.BlockedCountries.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public class BlockedCountriesController : BaseController
    {
        private readonly IMediator _mediator;

        public BlockedCountriesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("block")]
        public async Task<IActionResult> BlockCountry([FromBody] AddBlockedCountryCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(new { message = "Country blocked successfully", id });
        }

        [HttpGet("blocked")]
        public async Task<IActionResult> GetAllBlockedCountries([FromQuery] string? searchTerm,
                                                                [FromQuery] string? countryCode,
                                                                [FromQuery] int pageNumber = 1,
                                                                [FromQuery] int pageSize = 10)
        {
            var query = new GetAllBlockedCountriesQuery
            {
                SearchTerm = searchTerm,
                CountryCode = countryCode,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }


        [HttpDelete("block")]
        public async Task<IActionResult> Delete([FromBody] DeleteBlockedCountryCommand command)
        {
            var id = await _mediator.Send(command);
            return Ok(new { message = "Country Delete successfully", id });
        }

    }
}
