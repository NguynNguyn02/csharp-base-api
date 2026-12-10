using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseApi.Core.Filter;
using BaseApi.Core.Order;
using BaseApi.Core.Page;

namespace BaseApi.Core.Queries;

public interface IFopRequest : IFilterRequest, IOrderRequest, IPageRequest
{

}
