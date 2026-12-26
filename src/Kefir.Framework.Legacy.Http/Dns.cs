// PORTED_CLASS: Framework.Legacy.Http.Dns.IDns
// PORTED_CLASS: Framework.Legacy.Http.Dns.Dns
// PORTED_CLASS: Framework.Legacy.Http.Dns.AttemptsDns
using System.Collections.Generic;
using System.Net;
using System.Text;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;

namespace Framework.Legacy.Http.Dns
{
    public interface IDns
    {
        IAwaiter<IEither<string, IReadOnlyCollection<IPAddress>>> GetHostAddresses(string host);
    }

    public abstract class Dns : IDns
    {
        // PORTED_RVA: 0x88fe388
        protected Dns()
        {
        }

        public abstract IAwaiter<IEither<string, IReadOnlyCollection<IPAddress>>> GetHostAddresses(string host);
    }

    public class AttemptsDns : Dns
    {
        private readonly IDns _dns;
        private readonly int _attempts;

        // PORTED_RVA: 0x88fe34c
        public AttemptsDns(IDns dns, int attempts)
        {
            _dns = dns;
            _attempts = attempts;
        }

        // PORTED_RVA: 0x88fe390
        // PORTED_RVA: 0x88fe47c
        // PORTED_RVA: 0x88feb10
        public override async IAwaiter<IEither<string, IReadOnlyCollection<IPAddress>>> GetHostAddresses(string host)
        {
            StringBuilder stringBuilder = new StringBuilder();
            for (int attempts = _attempts; attempts > 0; attempts--)
            {
                IEither<string, IReadOnlyCollection<IPAddress>> result = await _dns.GetHostAddresses(host);
                if (result.IsRight)
                {
                    return new Right<string, IReadOnlyCollection<IPAddress>>(result.AsRight);
                }
                stringBuilder.AppendLine(result.AsLeft);
            }
            return new Left<string, IReadOnlyCollection<IPAddress>>(stringBuilder.ToString());
        }
    }
}
