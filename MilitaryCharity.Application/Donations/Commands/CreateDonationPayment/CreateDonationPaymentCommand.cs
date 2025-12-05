using MediatR;
using MilitaryCharity.Application.Common.Models;
using MilitaryCharity.Application.Payments.Models;

namespace MilitaryCharity.Application.Donations.Commands.CreateDonationPayment;

public sealed record CreateDonationPaymentCommand(
    Guid CampaignId,
    decimal Amount,
    string Currency,
    bool IsAnonymous,
    string? PayerEmail,
    string? PayerName) : IRequest<Result<LiqPayForm>>;

