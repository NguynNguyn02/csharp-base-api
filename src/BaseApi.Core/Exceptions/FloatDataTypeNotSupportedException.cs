using BaseApi.Core.Exceptions;

namespace BaseApi.Core.Exceptions;

public class FloatDataTypeNotSupportedException : FopException
{
    public FloatDataTypeNotSupportedException(string message) : base(message) { }
}
