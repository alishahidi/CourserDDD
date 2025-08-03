using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class TitleIsNullOrEmptyException() : CourseManagementException("Title cannot be null or empty string");