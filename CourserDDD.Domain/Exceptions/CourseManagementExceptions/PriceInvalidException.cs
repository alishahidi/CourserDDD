using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class PriceInvalidException() : CourseManagementException("Price invalid.");