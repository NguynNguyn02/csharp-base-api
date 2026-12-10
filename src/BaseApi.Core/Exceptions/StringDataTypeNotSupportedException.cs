namespace BaseApi.Core.Exceptions;

public class StringDataTypeNotSupportedException : FopException
{

    public StringDataTypeNotSupportedException(string message) : base(message) { }

}
