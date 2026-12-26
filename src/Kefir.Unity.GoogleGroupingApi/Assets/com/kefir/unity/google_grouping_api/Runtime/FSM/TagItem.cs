// PORTED_CLASS: Assets.com.kefir.unity.google_grouping_api.Runtime.FSM.TagItem
using System.Net;

namespace Assets.com.kefir.unity.google_grouping_api.Runtime.FSM
{
    public class TagItem
    {
        // PORTED_RVA: 0x8c5514c
        public string Data { get; }

        // PORTED_RVA: 0x8c55154
        // PORTED_RVA: 0x8c5515c
        public TagState State { get; set; }

        public HttpStatusCode? ResponseStatusCode;

        // PORTED_RVA: 0x8c55100
        public TagItem(string data, TagState state, HttpStatusCode? responseStatusCode = null)
        {
            Data = data;
            State = state;
            ResponseStatusCode = responseStatusCode;
        }

        // PORTED_RVA: 0x8c55164
        public override string ToString()
        {
            return string.Format("State: {0}, Data: '{1}', ResponseStatusCode: '{2}'", State, Data, ResponseStatusCode);
        }
    }
}
