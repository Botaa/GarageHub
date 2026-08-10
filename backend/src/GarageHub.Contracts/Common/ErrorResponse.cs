namespace GarageHub.Contracts.Common;

public sealed record ErrorResponse(ErrorDetail Error);

public sealed record ErrorDetail(string Code, string Message, object? Details = null);
