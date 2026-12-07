using System.Reflection;
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace PR9.Swagger;

public class ApiVersionDropdownOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var versions = GetSupportedVersions(context.MethodInfo);
        if (versions.Count == 0)
        {
            return;
        }

        operation.Parameters ??= [];

        var currentVersion = context.ApiDescription.GetApiVersion()?.ToString() ?? versions[0];

        var parameter = operation.Parameters.FirstOrDefault(p => p.Name == "api-version" && p.In == ParameterLocation.Query);
        if (parameter is null)
        {
            parameter = new OpenApiParameter
            {
                Name = "api-version",
                In = ParameterLocation.Query
            };
            operation.Parameters.Add(parameter);
        }

        parameter.Required = true;
        parameter.Description = "Версия API";
        parameter.Schema = new OpenApiSchema
        {
            Type = "string",
            Enum = versions.Select(v => (IOpenApiAny)new OpenApiString(v)).ToList(),
            Default = new OpenApiString(currentVersion)
        };
    }

    private static List<string> GetSupportedVersions(MethodInfo method)
    {
        var attributes = method.GetCustomAttributes<ApiVersionAttribute>(true)
            .Concat(method.DeclaringType?.GetCustomAttributes<ApiVersionAttribute>(true) ?? []);

        return attributes
            .SelectMany(a => a.Versions)
            .Select(v => v.ToString())
            .Distinct()
            .ToList();
    }
}
