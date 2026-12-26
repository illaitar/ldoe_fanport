using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Checksum;
using Models.Message;

namespace Assets.Core.Manager.Requests.Socket
{
    public class SaveSocketRequest : SocketRequest
    {
        private readonly string _uid;

        public SaveSocketRequest(string url, string requestId, byte[] data, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            _uid = param["uid"];
            long checksum = new Crc32().Compute(data);
            long appChecksum = Convert.ToInt64(param["crc"]);
            Message = new GoogleV2SetMessage(appChecksum, data, checksum);
        }

        public override bool CheckFail(string uid)
        {
            if (SoftFreezed)
            {
                return true;
            }
            return !_uid.Equals(uid);
        }
    }
}
