using BaseApi.Core.Exceptions;

namespace BaseApi.Core.Exceptions;

public class FilterOperatorNotFoundException : FopException
{
    public FilterOperatorNotFoundException(string message) : base(message)
    {
    }
}
