using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DCH.v2.ActionFilters.FilterAttributeCreate
{
    public class ValidationFilterAttribute : IActionFilter
    {
        //private readonly ILoggerService _logger;
        //public ValidationFilterAttribute(ILoggerService logger)
        //{
        //    _logger = logger;
        //}

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var action = context.RouteData.Values["action"];
            var controller = context.RouteData.Values["controller"];

            if (!context.ModelState.IsValid)
            {
                //_logger.LogError($"Invalid model state for the object. Controller: {controller}, action: {action}");
                context.Result = new UnprocessableEntityObjectResult(context.ModelState);
            }
            var param = context.ActionArguments
                .SingleOrDefault(x => x.Value.ToString().Contains("DTO")).Value;
            if (param == null)
            {
                //_logger.LogError($"Object sent from client is null. Controller: {controller}, action: {action}");
                context.Result = new BadRequestObjectResult($"Object is null. Controller: {controller}, action: {action}");
                return;
            }

        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}

