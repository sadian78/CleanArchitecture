using CandleShop.Framework.Application.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CandleShop.Framework.Infrastructure.Services
{
    public class EmailServices : INotification
    {
        public Task SendAsync(string message, string destination)
        {
            throw new NotImplementedException();
        }
    }
}
