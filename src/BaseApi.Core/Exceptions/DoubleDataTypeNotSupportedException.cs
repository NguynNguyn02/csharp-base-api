using BaseApi.Core.Exceptions;

namespace BaseApi.Core.Exceptions;

public class DoubleDataTypeNotSupportedException : FopException
{
    public DoubleDataTypeNotSupportedException(string message) : base(message) { }
}
