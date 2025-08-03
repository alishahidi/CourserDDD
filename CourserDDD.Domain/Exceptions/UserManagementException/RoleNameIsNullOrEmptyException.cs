using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class RoleNameIsNullOrEmptyException() : UserManagementException("RoleName cannot be null or empty string");