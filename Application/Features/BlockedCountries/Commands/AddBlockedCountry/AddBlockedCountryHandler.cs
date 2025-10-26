using Application.Interfaces;
using Domain.Entities;
using FluentValidation;
using MediatR;

namespace Application.Features.BlockedCountries.Commands.AddBlockedCountry
{
    public class AddBlockedCountryHandler : IRequestHandler<AddBlockedCountryCommand, object>
    {
        private readonly IBlockedCountryRepository _repository;
        private readonly IValidator<AddBlockedCountryCommand> _validator;

        public AddBlockedCountryHandler(
            IBlockedCountryRepository repository,
            IValidator<AddBlockedCountryCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<object> Handle(AddBlockedCountryCommand request, CancellationToken cancellationToken)
        {
            // validation
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return new
                {
                    Success = false,
                    Message = "Validation failed",
                    Errors = errors
                };
            }

            // duplicate code, name
            var existingCountries = await _repository.GetAllAsync();

            var isDuplicateCode = existingCountries
                .Any(c => c.CountryCode.Equals(request.CountryCode, StringComparison.OrdinalIgnoreCase));

            if (isDuplicateCode)
            {
                return new
                {
                    Success = false,
                    Message = $"Country with code '{request.CountryCode}' is already blocked."
                };
            }

            var isDuplicateName = existingCountries
                .Any(c => c.CountryName.Equals(request.CountryName, StringComparison.OrdinalIgnoreCase));

            if (isDuplicateName)
            {
                return new
                {
                    Success = false,
                    Message = $"Country '{request.CountryName}' is already blocked."
                };
            }

            var entity = new BlockedCountry(request.CountryName, request.CountryCode, request.Reason);
            await _repository.AddAsync(entity);

            return new
            {
                Success = true,
                Message = "Country blocked successfully.",
                Id = entity.Id
            };
        }
    }
}
