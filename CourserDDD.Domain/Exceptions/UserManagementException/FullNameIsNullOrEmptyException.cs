using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class FullNameIsNullOrEmptyException() : UserManagementException("FullName cannot be null or empty string");