using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class EmailIsNullOrEmptyException() : UserManagementException("Email cannot be null or empty string");