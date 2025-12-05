using FluentValidation;

namespace MilitaryCharity.Application.Payments.Commands.ProcessLiqPayCallback;

public sealed class ProcessLiqPayCallbackCommandValidator : AbstractValidator<ProcessLiqPayCallbackCommand>
{
    public ProcessLiqPayCallbackCommandValidator()
    {
        RuleFor(x => x.Data)
            .NotEmpty();

        RuleFor(x => x.Signature)
            .NotEmpty();
    }
}

