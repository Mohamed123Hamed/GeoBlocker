using FluentValidation;

namespace Application.Features.BlockedCountries.Commands.DeleteBlockedCountry
{
    public class DeleteBlockedCountryValidator : AbstractValidator<DeleteBlockedCountryCommand>
    {
        public DeleteBlockedCountryValidator()
        {
            RuleFor(x => x.CountryCode)
                .NotEmpty().WithMessage("Country code is required.");
        }
    }
}
