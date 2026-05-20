using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RealEstate.Domain.Common;

namespace RealEstate.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An exception occurred during request execution.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        int statusCode = StatusCodes.Status500InternalServerError;
        List<string> errors = new();

        switch (exception)
        {
            case NotFoundException notFoundEx:
                statusCode = StatusCodes.Status404NotFound;
                errors.Add(notFoundEx.Message);
                break;

            case ForbiddenException forbiddenEx:
                statusCode = StatusCodes.Status403Forbidden;
                errors.Add(forbiddenEx.Message);
                break;

            case UnauthorizedException unauthEx:
                statusCode = StatusCodes.Status401Unauthorized;
                errors.Add(unauthEx.Message);
                break;

            case ValidationException valEx:
                statusCode = StatusCodes.Status422UnprocessableEntity;
                errors.AddRange(valEx.Errors);
                break;

            case FluentValidation.ValidationException fValEx:
                statusCode = StatusCodes.Status422UnprocessableEntity;
                foreach (var err in fValEx.Errors)
                {
                    errors.Add(err.ErrorMessage);
                }
                break;

            default:
                statusCode = StatusCodes.Status500InternalServerError;
                var message = _env.IsDevelopment() ? exception.Message : "Произошла внутренняя ошибка сервера.";
                errors.Add(message);
                break;
        }

        context.Response.StatusCode = statusCode;

        var response = GenericResponse<object>.Failure(errors, statusCode);

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
