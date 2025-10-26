using Application.DTOs;
using Application.Interfaces;
using MediatR;

namespace Application.Features.BlockedCountries.Queries.GetAll
{
    public class GetAllBlockedCountriesHandler : IRequestHandler<GetAllBlockedCountriesQuery, PagedResult<BlockedCountryDto>>
    {
        private readonly IBlockedCountryRepository _repository;

        public GetAllBlockedCountriesHandler(IBlockedCountryRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResult<BlockedCountryDto>> Handle(GetAllBlockedCountriesQuery request, CancellationToken cancellationToken)
        {
            var allCountries = await _repository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var search = request.SearchTerm.ToLower();
                allCountries = allCountries
                    .Where(c => c.CountryName.ToLower().Contains(search)
                             || c.CountryCode.ToLower().Contains(search)
                             || (c.Reason != null && c.Reason.ToLower().Contains(search)))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(request.CountryCode))
            {
                allCountries = allCountries
                    .Where(c => c.CountryCode.Equals(request.CountryCode, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var totalCount = allCountries.Count();
            var items = allCountries
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(c => new BlockedCountryDto
                {
                    Id = c.Id,
                    CountryName = c.CountryName,
                    CountryCode = c.CountryCode,
                    Reason = c.Reason,
                    BlockedDate = c.BlockedDate
                })
                .ToList();

            return new PagedResult<BlockedCountryDto>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = request.PageNumber,
                PageSize = request.PageSize
            };
        }
    }
}
