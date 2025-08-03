using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class BioIsNullOrEmptyException() : CourseManagementException("Bio cannot be null or empty string");