using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CandleShop.Framework.Domain
{
    public enum ErrorType
    {
        NotFound=1,
        Confilictd=2,
        Failuer=3,
        Validation=4,
        Problem=5
    }
}
