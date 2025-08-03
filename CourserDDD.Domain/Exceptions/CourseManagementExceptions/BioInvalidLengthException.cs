using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class BioInvalidLengthException() : CourseManagementException("Bio is too long");