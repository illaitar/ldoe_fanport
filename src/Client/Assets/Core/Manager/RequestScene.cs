using System.Collections.Generic;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Manager
{
    public class RequestScene : Awaiter<bool>
    {
        public string Id { get; private set; }
        public IDictionary<string, object> Param { get; private set; }

        public RequestScene(string id, IDictionary<string, object> param)
        {
            Id = id;
            Param = param;
        }
    }
}
