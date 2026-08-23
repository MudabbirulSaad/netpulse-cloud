using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NetPulse.Cloud.Core.Models;
using NetPulse.Cloud.Core.Services;
using NetPulse.Cloud.Core.Validation;
using NetPulse.Cloud.Web.Services;

namespace NetPulse.Cloud.Web.Pages;

public sealed class IndexModel(
    IHttpTargetValidator httpTargetValidator,
    IHostnameValidator hostnameValidator,
    IHttpProbeService httpProbeService,
    IDnsProbeService dnsProbeService,
    ApplicationMetadata metadata,
    ILogger<IndexModel> logger) : PageModel
{
    private static readonly EventId ValidationRejected = new(1201, "NetPulse.Validation.Rejected");

    public ApplicationMetadata Metadata { get; } = metadata;

    [BindProperty]
    [ValidateNever]
    public string? HttpTarget { get; set; } = "https://example.com";

    [BindProperty]
    [ValidateNever]
    public string? DnsHostname { get; set; } = "example.com";

    public HttpProbeResult? HttpResult { get; private set; }

    public DnsProbeResult? DnsResult { get; private set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostHttpAsync(CancellationToken cancellationToken)
    {
        var validation = httpTargetValidator.Validate(HttpTarget);
        if (!validation.IsValid)
        {
            RecordValidationFailure("HTTP", validation.ErrorCode, HttpTarget?.Length ?? 0);
            ModelState.AddModelError(nameof(HttpTarget), validation.Message!);
            return Page();
        }

        HttpTarget = validation.Value!.AbsoluteUri;
        HttpResult = await httpProbeService.ProbeAsync(validation.Value, cancellationToken);
        return Page();
    }

    public async Task<IActionResult> OnPostDnsAsync(CancellationToken cancellationToken)
    {
        var validation = hostnameValidator.Validate(DnsHostname);
        if (!validation.IsValid)
        {
            RecordValidationFailure("DNS", validation.ErrorCode, DnsHostname?.Length ?? 0);
            ModelState.AddModelError(nameof(DnsHostname), validation.Message!);
            return Page();
        }

        DnsHostname = validation.Value!;
        DnsResult = await dnsProbeService.ResolveAsync(validation.Value!, cancellationToken);
        return Page();
    }

    private void RecordValidationFailure(string probeType, string? errorCode, int inputLength)
    {
        logger.LogWarning(
            ValidationRejected,
            "NetPulse.Validation.Rejected ProbeType {ProbeType} ErrorCode {ErrorCode} InputLength {InputLength} RequestId {RequestId}",
            probeType,
            errorCode,
            inputLength,
            HttpContext.TraceIdentifier);
    }
}
