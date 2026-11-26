namespace Core.Application.Swagger
{
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.OpenApi;
    using Swashbuckle.AspNetCore.SwaggerGen;

    public class AuthOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var noAuthAttributes = (context.MethodInfo.DeclaringType?.GetCustomAttributes(true)
                ?? Enumerable.Empty<object>())
                .Union(context.MethodInfo.GetCustomAttributes(true))
                .OfType<AllowAnonymousAttribute>();

            if (noAuthAttributes.Any())
            {
                operation.Description += " (No Auth Required)";
            }
            else
            {
                operation.Description += " (Auth Required)";
            }
        }
    }
}
