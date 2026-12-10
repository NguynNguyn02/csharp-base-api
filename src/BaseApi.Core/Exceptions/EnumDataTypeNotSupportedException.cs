using BaseApi.Core.Exceptions;

namespace BaseApi.Core.Exceptions;

public class EnumDataTypeNotSupportedException : FopException
{
    public EnumDataTypeNotSupportedException(string message) : base(message) { }
}
