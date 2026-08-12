using FluentValidation;
using GarageHub.Application.Common.Exceptions;
using GarageHub.Contracts.Common;
using Microsoft.AspNetCore.Diagnostics;

namespace GarageHub.API.Errors;

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, code, message, details) = exception switch
        {
            RequestValidationException validationException => (
                StatusCodes.Status400BadRequest,
                "VALIDATION_ERROR",
                validationException.Message,
                (object?)validationException.Errors),
            NotFoundException => (
                StatusCodes.Status404NotFound,
                "NOT_FOUND",
                exception.Message,
                null),
            ConflictException => (
                StatusCodes.Status409Conflict,
                "CONFLICT",
                exception.Message,
                null),
            UnauthorizedException => (
                StatusCodes.Status401Unauthorized,
                "UNAUTHORIZED",
                exception.Message,
                null),
            ValidationException validationException => (
                StatusCodes.Status400BadRequest,
                "VALIDATION_ERROR",
                validationException.Message,
                null),
            BadHttpRequestException => (
                StatusCodes.Status400BadRequest,
                "INVALID_REQUEST",
                "The request body could not be read.",
                null),
            _ => (
                StatusCodes.Status500InternalServerError,
                "UNEXPECTED_ERROR",
                "An unexpected error occurred.",
                null),
        };

        if (statusCode == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled request exception");
        }

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(
            new ErrorResponse(new ErrorDetail(code, message, details)),
            cancellationToken);

        return true;
    }
}
