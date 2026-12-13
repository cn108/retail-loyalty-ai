namespace RetailLoyalty.Application.Common;

/// <summary>The caller is authenticated but not allowed to perform this action.</summary>
public sealed class ForbiddenAccessException(string message) : Exception(message);

/// <summary>The requested resource does not exist for this caller.</summary>
public sealed class NotFoundException(string message) : Exception(message);

/// <summary>The request is not valid for the current state.</summary>
public sealed class ValidationFailedException(string message) : Exception(message);
