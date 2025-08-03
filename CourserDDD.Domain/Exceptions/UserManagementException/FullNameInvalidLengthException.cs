using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class FullNameInvalidLengthException() : UserManagementException("FullName is too long");