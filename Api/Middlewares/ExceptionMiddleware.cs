using System; 
using Microsoft.AspNetCore.Mvc;
using App.Exceptions;
using System.ComponentModel.DataAnnotations;
namespace Api.Middlewares;
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An unexpected error occurred.");

            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        var problem = new ProblemDetails
        {
            Instance = context.Request.Path
        };

        switch (exception)
        {
            case KeyNotFoundException:
                problem.Status = StatusCodes.Status404NotFound;
                problem.Title = "Resource not found";
                problem.Detail = exception.Message;
                break;
                
            case NotFoundException:
               problem.Status = StatusCodes.Status404NotFound;
               problem.Title = "Resource not found";
               problem.Detail = exception.Message;
               break;

            case ConflictException:
              problem.Status = StatusCodes.Status409Conflict;
              problem.Title = "Resource conflict";
              problem.Detail = exception.Message;
              break;  
              
              
            case UnauthorizedAccessException:
               problem.Status = StatusCodes.Status401Unauthorized;
               problem.Title = "Unauthorized";
               problem.Detail = exception.Message;
               break;

           case ValidationException:
               problem.Status = StatusCodes.Status400BadRequest;
               problem.Title = "Validation failed";
               problem.Detail = exception.Message;
               break;   

            default:
                problem.Status = StatusCodes.Status500InternalServerError;
                problem.Title = "Internal Server Error";
                problem.Detail = "An unexpected error occurred.";
                break;
        }

        context.Response.StatusCode = problem.Status.Value;

        context.Response.ContentType =
            "application/problem+json";

        await context.Response.WriteAsJsonAsync(problem);
    }
}