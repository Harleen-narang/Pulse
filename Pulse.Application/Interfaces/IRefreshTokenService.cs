using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface IRefreshTokenService
    {
        string GenerateRefreshToken();
    }
}
