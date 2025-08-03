using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class EmailInvalidException() : UserManagementException("Email invalid format.");