using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sparkle.Application.Utilities.Mediator
{
    public interface IRequest<TResponse>
    {
        // The request will return a response of type TResponse
    }

    public interface IRequest
    {
        // The request will not return a response
    }
}
