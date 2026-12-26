// PORTED_CLASS: Framework.Http.HttpHeaders.IHttpHeaders
using System.Collections.Generic;

namespace Framework.Http.HttpHeaders
{
    public interface IHttpHeaders
    {
        bool TryGetValues(string name, out IEnumerable<string> values);
    }
}
