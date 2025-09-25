using CandleShop.Framework.Application.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace CandleShop.Framework.Infrastructure.Services
{
    public class GuidGenerator : IIdGenerator<Guid>
    {
        public Guid Next()
        {
            return (Guid)Ulid.NewUlid();
        }
    }
}
