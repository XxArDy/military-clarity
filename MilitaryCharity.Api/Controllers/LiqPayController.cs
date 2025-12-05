using MediatR;
using Microsoft.AspNetCore.Mvc;
using MilitaryCharity.Application.Payments.Commands.ProcessLiqPayCallback;

namespace MilitaryCharity.Api.Controllers;

[ApiController]
[Route("api/payments/liqpay")]
public sealed class LiqPayController(ISender sender, IConfiguration configuration, ILogger<LiqPayController> logger) : ControllerBase
{
    [HttpPost("webhook")]
    public async Task<IActionResult> Callback([FromForm] LiqPayCallbackRequest request, CancellationToken cancellationToken)
    {
        logger.LogInformation("Webhook called. Data length: {DataLength}, Signature length: {SignatureLength}", 
            request.Data?.Length ?? 0, request.Signature?.Length ?? 0);

        if (string.IsNullOrWhiteSpace(request.Data) || string.IsNullOrWhiteSpace(request.Signature))
        {
            logger.LogWarning("Webhook called with missing data or signature");
            return BadRequest("Missing data or signature");
        }

        var result = await sender.Send(new ProcessLiqPayCallbackCommand(request.Data, request.Signature), cancellationToken);

        if (!result.IsSuccess)
        {
            logger.LogWarning("Webhook processing failed: {Error}", result.Error);
            return BadRequest(result.Error);
        }

        logger.LogInformation("Webhook processed successfully");
        return Ok(new { status = "processed" });
    }

    [HttpPost("result")]
    [HttpGet("result")]
    public async Task<IActionResult> HandleResult(CancellationToken cancellationToken)
    {
        logger.LogInformation("Result endpoint called. Method: {Method}", Request.Method);

        // LiqPay може відправляти дані через POST (form data) або GET (query string)
        string? data = null;
        string? signature = null;

        if (Request.Method == "POST")
        {
            data = Request.Form["data"].FirstOrDefault();
            signature = Request.Form["signature"].FirstOrDefault();
            logger.LogInformation("POST request - Data: {HasData}, Signature: {HasSignature}", 
                !string.IsNullOrWhiteSpace(data), !string.IsNullOrWhiteSpace(signature));
        }
        else if (Request.Method == "GET")
        {
            data = Request.Query["data"].FirstOrDefault();
            signature = Request.Query["signature"].FirstOrDefault();
            logger.LogInformation("GET request - Data: {HasData}, Signature: {HasSignature}", 
                !string.IsNullOrWhiteSpace(data), !string.IsNullOrWhiteSpace(signature));
        }

        // Якщо дані є, обробляємо платіж
        if (!string.IsNullOrWhiteSpace(data) && !string.IsNullOrWhiteSpace(signature))
        {
            logger.LogInformation("Processing payment callback. Data length: {DataLength}", data.Length);
            var result = await sender.Send(new ProcessLiqPayCallbackCommand(data, signature), cancellationToken);
            
            if (!result.IsSuccess)
            {
                logger.LogError("Payment processing failed: {Error}", result.Error);
            }
            else
            {
                logger.LogInformation("Payment processed successfully");
            }
        }
        else
        {
            logger.LogWarning("Result endpoint called but no data or signature provided. Data: {HasData}, Signature: {HasSignature}", 
                !string.IsNullOrWhiteSpace(data), !string.IsNullOrWhiteSpace(signature));
        }

        // Завжди робимо redirect на клієнт, щоб користувач не залишився на сторінці оплати
        var clientUrl = configuration["ClientApp:Url"] ?? "http://localhost:4200";
        return Redirect($"{clientUrl}/payment/result");
    }
}

public sealed record LiqPayCallbackRequest
{
    [FromForm(Name = "data")]
    public required string Data { get; init; }

    [FromForm(Name = "signature")]
    public required string Signature { get; init; }
}

