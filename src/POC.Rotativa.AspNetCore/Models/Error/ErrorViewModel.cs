namespace POC.Rotativa.AspNetCore.Models.Error;

public class ErrorViewModel
{
    public string RequestId { get; init; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}
