using Asp.Versioning.ApiExplorer;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace PR9.Swagger;

public class ConfigureSwaggerOptions : IConfigureNamedOptions<SwaggerGenOptions>
{
    private readonly IApiVersionDescriptionProvider _provider;

    public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider) => _provider = provider;

    public void Configure(SwaggerGenOptions options) => Configure(Options.DefaultName, options);

    public void Configure(string? name, SwaggerGenOptions options)
    {
        options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Вставьте ваш JWT-токен"
        });

        options.OperationFilter<AuthorizeCheckOperationFilter>();
        options.OperationFilter<ApiVersionDropdownOperationFilter>();

        foreach (var description in _provider.ApiVersionDescriptions)
        {
            options.SwaggerDoc(description.GroupName, new OpenApiInfo
            {
                Title = "PR9 Online Store API",
                Version = description.ApiVersion.ToString(),
                Description = description.IsDeprecated
                    ? "Версия API устарела."
                    : $"Версия API {description.ApiVersion}."
            });
        }

        // Одинаковые маршруты разных версий попадают в разные Swagger-документы,
        // поэтому Swashbuckle не считает их конфликтом. Нейтральные контроллеры
        // (без версии) показываются в каждом документе.
        options.DocInclusionPredicate((documentName, apiDescription) =>
            apiDescription.GetApiVersion() is null || apiDescription.GroupName == documentName);
    }
}
