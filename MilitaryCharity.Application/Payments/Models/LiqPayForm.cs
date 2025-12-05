namespace MilitaryCharity.Application.Payments.Models;

public sealed record LiqPayForm(
    string Data,
    string Signature,
    string CheckoutUrl = "https://www.liqpay.ua/api/3/checkout");

