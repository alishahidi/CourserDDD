using CourserDDD.Shared.Abstraction.Exceptions;

namespace CourserDDD.Exceptions;

internal class AmountInvalidException() : PaymentManagementException("Amount invalid.");