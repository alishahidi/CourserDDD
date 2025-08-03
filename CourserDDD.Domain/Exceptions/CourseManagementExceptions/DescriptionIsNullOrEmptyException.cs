using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class DescriptionIsNullOrEmptyException() : CourseManagementException("Description cannot be null or empty string");