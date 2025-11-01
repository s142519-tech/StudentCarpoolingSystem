using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.RazorPages;

public class ErrorModel : PageModel
{
    public string? RequestId { get; set; }
    public string? Message { get; set; }

    public void OnGet(int? code = null)
    {
        RequestId = HttpContext.TraceIdentifier;
        if (code.HasValue) Message = $"HTTP Status Code: {code.Value}";
        var exceptionHandlerPathFeature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
        if (exceptionHandlerPathFeature?.Error != null)
        {
            Message = exceptionHandlerPathFeature.Error.Message;
        }
    }
}
