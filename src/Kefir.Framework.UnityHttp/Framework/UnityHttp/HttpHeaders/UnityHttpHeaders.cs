// PORTED_CLASS: Framework.UnityHttp.HttpHeaders.UnityHttpHeaders
using System;
using System.Collections.Generic;
using Framework.Http.HttpHeaders;

namespace Framework.UnityHttp.HttpHeaders
{
    public class UnityHttpHeaders : IHttpHeaders
    {
        private readonly IReadOnlyDictionary<string, string> _headers;

        // PORTED_RVA: 0x89207a8
        public UnityHttpHeaders(IReadOnlyDictionary<string, string> headers)
        {
            _headers = headers;
        }

        // PORTED_RVA: 0x89207e4
        public bool TryGetValues(string name, out IEnumerable<string> values)
        {
            if (_headers.TryGetValue(name, out string value))
            {
                values = value.Split(',', StringSplitOptions.None);
                return true;
            }

            values = null;
            return false;
        }
    }
}
