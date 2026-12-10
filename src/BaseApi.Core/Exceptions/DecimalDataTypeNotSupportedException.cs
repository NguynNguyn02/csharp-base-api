using BaseApi.Core.Exceptions;

namespace BaseApi.Core.Exceptions;

public class DecimalDataTypeNotSupportedException : FopException
{
    public DecimalDataTypeNotSupportedException(string message) : base(message) { }
}
