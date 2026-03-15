using Core.Entities;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace API.Filters
{
    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!context.ModelState.IsValid)
            {
                ResultInfo resultResponse = new ResultInfo();
                resultResponse.StatusCode = HttpStatusCode.BadRequest;
                resultResponse.Data = context.ModelState.SelectMany(x => x.Value.Errors).ToList();
                resultResponse.DisplayMessage = "Invalid Data";

                context.Result = new BadRequestObjectResult(resultResponse);
            }
        }
    }
}
