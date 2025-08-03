using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class VideoUrlInvalidUriException() : CourseManagementException("Video url is invalid.");