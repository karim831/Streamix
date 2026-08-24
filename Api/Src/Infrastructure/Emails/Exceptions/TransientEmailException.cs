namespace Infrastructure.Emails.Exceptions;

public sealed class TransientEmailException(
    string operation, 
    Exception ex) : Exception($"Transient email error during '{operation}'.", ex);