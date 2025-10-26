using FluentValidation;

namespace Application.Features.BlockedCountries.Commands.AddBlockedCountry
{
    public class AddBlockedCountryValidator : AbstractValidator<AddBlockedCountryCommand>
    {
        public AddBlockedCountryValidator()
        {
            RuleFor(x => x.CountryName)
                .NotEmpty().WithMessage("Country name is required.")
                .MinimumLength(2).WithMessage("Country name must be at least 2 characters long.")
                .MaximumLength(100).WithMessage("Country name must be less than 100 characters.");

            RuleFor(x => x.CountryCode)
                .NotEmpty().WithMessage("Country code is required.")
                .Length(2).WithMessage("Country code must be exactly 2 characters.")
                .Matches("^[A-Z]{2}$").WithMessage("Country code must be in uppercase letters (e.g., 'US', 'EG').");

            RuleFor(x => x.Reason)
                .MaximumLength(250).WithMessage("Reason must be less than 250 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Reason));
        }
    }
}
