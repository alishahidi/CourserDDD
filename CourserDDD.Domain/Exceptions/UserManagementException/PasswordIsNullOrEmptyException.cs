using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class PasswordIsNullOrEmptyException() : UserManagementException("Password cannot be null or empty string");