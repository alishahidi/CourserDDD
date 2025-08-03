using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class VideoUrlIsNullOrEmptyException() : CourseManagementException("VideoUrl cannot be null or empty string");