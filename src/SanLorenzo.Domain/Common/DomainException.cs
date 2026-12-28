namespace SanLorenzo.Domain.Common;

/// <summary>Se lanza cuando se intenta romper una regla del dominio.</summary>
public class DomainException(string message) : Exception(message);