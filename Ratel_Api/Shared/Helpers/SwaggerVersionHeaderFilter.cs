using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Ratel_Api.Shared.Helpers
{
    public class SwaggerVersionHeaderFilter :IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            if (operation.Parameters == null)
                operation.Parameters = new List<OpenApiParameter>();

            // Add Accept header parameter
            operation.Parameters.Add(new OpenApiParameter
            {
                Name = "Accept",
                In = ParameterLocation.Header,
                Required = true,
                Description = "Set API version, e.g., application/json; version=1.0",
                Schema = new OpenApiSchema
                {
                    Type = "string",
                    Default = new OpenApiString("application/json; version=1.0")
                }
            });
        }
    }
}
