using MediatR;

namespace Application.Features.BlockedCountries.Commands.AddBlockedCountry
{
    public class AddBlockedCountryCommand : IRequest<object>
    {
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public string? Reason { get; set; }
    }
}
