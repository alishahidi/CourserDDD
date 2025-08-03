using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class TitleInvalidLengthException() : CourseManagementException("Title is too long");