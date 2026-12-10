using BaseApi.Core.Exceptions;

namespace BaseApi.Core.Exceptions;

public class IntDataTypeNotSupportedException : FopException
{
    public IntDataTypeNotSupportedException(string message) : base(message) { }
}
