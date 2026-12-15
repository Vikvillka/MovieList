namespace MovieList.Api.Modules.Library;

/// <summary>Raised when a movie already exists in the library. Maps to HTTP 409.</summary>
public sealed class LibraryConflictException(string message) : Exception(message);
