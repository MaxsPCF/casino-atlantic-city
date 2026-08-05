using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ControlService.API.Filters
{
    public class FormFileOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var formFileParams = context.ApiDescription.ActionDescriptor.Parameters
                .Where(p => p.ParameterType == typeof(IFormFile) || p.ParameterType == typeof(IFormFileCollection))
                .ToList();

            if (!formFileParams.Any())
                return;

            // Eliminar los parámetros IFormFile de los parámetros normales
            var fileParams = operation.Parameters.Where(p => formFileParams.Any(f => f.Name == p.Name)).ToList();
            foreach (var param in fileParams)
            {
                operation.Parameters.Remove(param);
            }

            // Configurar el request body como multipart/form-data
            operation.RequestBody = new OpenApiRequestBody
            {
                Content = new Dictionary<string, OpenApiMediaType>
                {
                    ["multipart/form-data"] = new OpenApiMediaType
                    {
                        Schema = new OpenApiSchema
                        {
                            Type = "object",
                            Properties = new Dictionary<string, OpenApiSchema>
                            {
                                ["file"] = new OpenApiSchema
                                {
                                    Type = "string",
                                    Format = "binary",
                                    Description = "Archivo a cargar"
                                },
                                ["periodo"] = new OpenApiSchema
                                {
                                    Type = "string",
                                    Description = "Período del archivo"
                                }
                            },
                            Required = new HashSet<string> { "file", "periodo" }
                        }
                    }
                }
            };
        }
    }
}
