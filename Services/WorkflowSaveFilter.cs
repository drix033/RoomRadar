using Microsoft.AspNetCore.Mvc.Filters;

namespace RoomRadar.Services;

public class WorkflowSaveFilter : IAsyncActionFilter
{
    private readonly CampusDatabase _campus;

    public WorkflowSaveFilter(CampusDatabase campus)
    {
        _campus = campus;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executed = await next();
        if (executed.Exception is not null) return;
        if (!HttpMethods.IsPost(context.HttpContext.Request.Method)) return;

        var controller = context.RouteData.Values["controller"]?.ToString();
        if (controller is not ("Instructor" or "Beadle" or "Utility")) return;
        await _campus.SaveWorkflowAsync(context.HttpContext.RequestAborted);
    }
}
