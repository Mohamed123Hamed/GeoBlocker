using Application.Interfaces;
using FluentValidation;
using MediatR;

namespace Application.Features.BlockedCountries.Commands.DeleteBlockedCountry
{
    public class DeleteBlockedCountryHandler : IRequestHandler<DeleteBlockedCountryCommand, object>
    {
        private readonly IBlockedCountryRepository _repository;
        private readonly IValidator<DeleteBlockedCountryCommand> _validator;

        public DeleteBlockedCountryHandler(IBlockedCountryRepository repository, IValidator<DeleteBlockedCountryCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<object> Handle(DeleteBlockedCountryCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                return new
                {
                    Success = false,
                    Message = "Validation failed.",
                    Errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList()
                };
            }

            var allCountries = await _repository.GetAllAsync();
            var country = allCountries.FirstOrDefault(c =>
                c.CountryCode.Equals(request.CountryCode, StringComparison.OrdinalIgnoreCase));

            if (country == null)
            {
                return new
                {
                    Success = false,
                    Message = $"Country '{request.CountryCode}' not found in blocked list."
                };
            }

            await _repository.DeleteAsync(country.Id);

            return new
            {
                Success = true,
                Message = $"Country '{request.CountryCode}' deleted successfully."
            };
        }
    }
}
