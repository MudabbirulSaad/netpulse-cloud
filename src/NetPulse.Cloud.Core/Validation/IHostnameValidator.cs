using NetPulse.Cloud.Core.Models;

namespace NetPulse.Cloud.Core.Validation;

public interface IHostnameValidator
{
    InputValidationResult<string> Validate(string? input);
}
