using FluentValidation;
using LabOrdersApi.DTOs;

namespace LabOrdersApi.Validators;

public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
{
    private static readonly string[] ValidTestTypes = { "CBC", "BMP", "Lipid Panel", "UA" };
    private static readonly string[] ValidPriorities = { "Routine", "STAT" };

    public CreateOrderRequestValidator()
    {
        RuleFor(x => x.PatientName)
            .NotEmpty().WithMessage("patientName is required.");

        RuleFor(x => x.TestType)
            .NotEmpty().WithMessage("testType is required.")
            .Must(t => ValidTestTypes.Contains(t, StringComparer.OrdinalIgnoreCase))
            .When(x => !string.IsNullOrEmpty(x.TestType))
            .WithMessage("testType must be one of: CBC, BMP, Lipid Panel, UA.");

        RuleFor(x => x.Priority)
            .NotEmpty().WithMessage("priority is required.")
            .Must(p => ValidPriorities.Contains(p, StringComparer.OrdinalIgnoreCase))
            .When(x => !string.IsNullOrEmpty(x.Priority))
            .WithMessage("priority must be Routine or STAT.");

        RuleFor(x => x.CollectionDate)
            .NotEmpty().WithMessage("collectionDate is required.")
            .Must(BeAValidDate)
            .When(x => !string.IsNullOrEmpty(x.CollectionDate))
            .WithMessage("collectionDate must be a valid date.")
            .Must(NotBeInThePast)
            .When(x => BeAValidDate(x.CollectionDate))
            .WithMessage("collectionDate must not be in the past.");
    }

    private static bool BeAValidDate(string? value) =>
        DateTime.TryParse(value, out _);

    private static bool NotBeInThePast(string? value)
    {
        if (!DateTime.TryParse(value, out var date)) return false;
        return date.Date >= DateTime.UtcNow.Date;
    }
}