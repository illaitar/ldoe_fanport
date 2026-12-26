using System;
using System.Collections.Generic;
using System.Text;
using Framework.Legacy.Core.Encoder;
using Framework.Legacy.Core.Value;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class LoadSocketRequest : SocketRequest
    {
        public LoadSocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            long crc = Convert.ToInt64(param["crc"]);
            Message = new GoogleV2GetMessage(crc);
        }

        protected override void SendDataError(IValue value)
        {
            if (value.AsString() == "invalid_checksum")
            {
                _response = "{\"error\":\"invalid_checksum\"}";
                _isComplete = true;
            }
            else
            {
                base.SendDataError(value);
            }
            AnalyticsManager.TrackClientError("LoadSocketRequest_errorerror = " + value.ToString(), "");
        }

        protected override void SendCompleted(IValue value)
        {
            if (value.IsNull)
            {
                _response = "{}";
            }
            else
            {
                _response = Encoding.UTF8.GetString(new JsonEncoder().Encode(value));
            }
            _isComplete = true;
        }
    }
}
