using BaseApi.Core.Exceptions;

namespace BaseApi.Core.Exceptions;

public class DateTimeDataTypeNotSupportedException : FopException
{
    public DateTimeDataTypeNotSupportedException(string message) : base(message) { }

}
