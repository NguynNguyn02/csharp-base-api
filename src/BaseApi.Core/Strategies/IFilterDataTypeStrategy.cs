using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseApi.Core.Filter;

namespace BaseApi.Core.Strategies;

public interface IFilterDataTypeStrategy
{
    string ConvertFilterToText(IFilter filter);
}
