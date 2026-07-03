using Microsoft.AspNetCore.Mvc;
using System.Net;
using Serilog;
using FluentValidation;

namespace InterviewPortfolio.API.Middleware
{
    public sealed class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                using (Serilog.Context.LogContext.PushProperty(
                "CorrelationId",
                context.TraceIdentifier))
                {
                    await _next(context);
                }
            }
            catch (Exception ex)
            {
                Log.Error(
                ex,
                "Unhandled exception while processing {Method} {Path}",
                context.Request.Method,
                context.Request.Path);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context,
            Exception exception)
        {
            context.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails();

            switch (exception)
            {
                case UnauthorizedAccessException:
                    context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;

                    problem.Title = "Unauthorized";

                    problem.Detail = "Invalid username or password.";

                    break;

                case KeyNotFoundException:

                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;

                    problem.Title = "Resource Not Found";

                    problem.Detail = exception.Message;

                    break;

                case ArgumentException:

                    context.Response.StatusCode = (int)HttpStatusCode.BadRequest;

                    problem.Title = "Bad Request";

                    problem.Detail = exception.Message;

                    break;

                case ValidationException validationException:

                    context.Response.StatusCode = 400;

                    problem.Title = "Validation Failed";

                    problem.Detail =
                        string.Join(
                            Environment.NewLine,
                            validationException.Errors
                                .Select(x => x.ErrorMessage));

                    break;

                default:

                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                    problem.Title = "Internal Server Error";

                    problem.Detail = "An unexpected error occurred.";

                    break;
            }

            problem.Status = context.Response.StatusCode;

            problem.Instance = context.Request.Path;

            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
