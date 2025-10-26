using MediatR;

namespace Application.Features.BlockedCountries.Commands.DeleteBlockedCountry
{
    public class DeleteBlockedCountryCommand : IRequest<object>
    {
        public string CountryCode { get; set; }

        public DeleteBlockedCountryCommand(string countryCode)
        {
            CountryCode = countryCode;
        }
    }
}
