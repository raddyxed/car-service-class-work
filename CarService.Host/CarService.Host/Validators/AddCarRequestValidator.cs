using CarService.Models.Requests;
using FluentValidation;

namespace CarService.Host.Validators;

public class AddCarRequestValidator : AbstractValidator<AddCarRequest>
{
    public AddCarRequestValidator()
    {
        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("Model is required.")
            .Length(2, 50).WithMessage("Model must be between 2 and 50 characters.");

        RuleFor(x => x.Year)
            .InclusiveBetween(1886, DateTime.Now.Year + 1)
            .WithMessage($"Year must be between 1886 and {DateTime.Now.Year + 1}.");
    }
}
