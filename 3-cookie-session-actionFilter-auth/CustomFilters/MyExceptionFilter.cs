using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace _3_cookie_session_actionFilter_auth.CustomFilters
{
    public class MyExceptionFilter: ActionFilterAttribute
    {
        // this action filter is applied to HomeController
        public override void OnActionExecuted(ActionExecutedContext context) // executed after action (that this filter is applied for)
        {
            Console.WriteLine($"After Action exception (exception happened), {context.ActionDescriptor.DisplayName}");
            if (context.Exception != null) // exception happened
            {
                context.ExceptionHandled = true;
                context.Result = new ContentResult() { Content = "Some error happened, we are working on it" };
            }
            base.OnActionExecuted(context);
        }
        public override void OnActionExecuting(ActionExecutingContext context) // executed before action (that this filter is applied for)
        {
            Console.WriteLine($"Before Action exception (exception happened), {context.ActionDescriptor.DisplayName}");
            base.OnActionExecuting(context);
        }
    }
}
