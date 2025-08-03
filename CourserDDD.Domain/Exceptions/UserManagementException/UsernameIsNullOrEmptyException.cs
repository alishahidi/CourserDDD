using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class UsernameIsNullOrEmptyException() : UserManagementException("Username cannot be null or empty string");