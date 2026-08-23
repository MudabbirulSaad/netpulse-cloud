using NetPulse.Cloud.Core.Models;

namespace NetPulse.Cloud.Core.Validation;

public interface IHttpTargetValidator
{
    InputValidationResult<Uri> Validate(string? input);
}
