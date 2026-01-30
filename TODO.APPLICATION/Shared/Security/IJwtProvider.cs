using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TODO.DOMAIN.Entities.User;

namespace TODO.APPLICATION.Shared.Security
{
    public interface IJwtProvider
    {
        string Generate(User user);
    }
}
