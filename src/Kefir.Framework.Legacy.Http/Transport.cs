// PORTED_CLASS: Framework.Legacy.Http.Transport.IHttpTransport
// PORTED_CLASS: Framework.Legacy.Http.Transport.HttpTransport
using System.Collections.Generic;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;

namespace Framework.Legacy.Http.Transport
{
    public interface IHttpTransport
    {
        IAwaiter<IEither<string, (int, byte[])>> Send(IEnumerable<KeyValuePair<string, string>> arguments);
    }

    public abstract class HttpTransport : IHttpTransport
    {
        // PORTED_RVA: 0x88fd8ec
        protected HttpTransport()
        {
        }

        public abstract IAwaiter<IEither<string, (int, byte[])>> Send(IEnumerable<KeyValuePair<string, string>> arguments);
    }
}
