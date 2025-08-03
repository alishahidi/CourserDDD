using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class PasswordInvalidException() : UserManagementException("Password invalid (lenght or is so week).");