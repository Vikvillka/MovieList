namespace MovieList.Api.Modules.Library;

/// <summary>Raised when a library update breaks a business rule. Maps to HTTP 400.</summary>
public sealed class LibraryValidationException(string message) : Exception(message);
