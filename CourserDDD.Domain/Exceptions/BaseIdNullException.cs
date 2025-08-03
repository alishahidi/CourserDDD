using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class BaseIdNullException() : CourseManagementException("Base Id cannot be null.");