using Application.DTOs;
using MediatR;

namespace Application.Features.BlockedCountries.Queries.GetAll
{
    public class GetAllBlockedCountriesQuery : IRequest<PagedResult<BlockedCountryDto>>
    {
        public string? SearchTerm { get; set; }
        public string? CountryCode { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
