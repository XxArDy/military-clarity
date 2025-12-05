using FluentValidation;

namespace MilitaryCharity.Application.Campaigns.Commands.CloseCampaign;

public sealed class CloseCampaignCommandValidator : AbstractValidator<CloseCampaignCommand>
{
    public CloseCampaignCommandValidator()
    {
        RuleFor(x => x.CampaignId)
            .NotEmpty();
    }
}

