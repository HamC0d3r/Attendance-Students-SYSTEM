using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Attendance.API.Filters
{
    public class AuthorizeSessionAttribute : Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var httpContext = context.HttpContext;
            var instructorId = httpContext.Session.GetInt32("InstructorId");
            if (instructorId == null)
            {
                context.Result = new UnauthorizedObjectResult(new { message = "Unauthorized - please login" });
                return;
            }
            await next();
        }
    }
}
