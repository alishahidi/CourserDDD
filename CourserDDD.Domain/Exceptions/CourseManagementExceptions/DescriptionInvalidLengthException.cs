using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class DescriptionInvalidLengthException() : CourseManagementException("Description is too long");