using System;
using System.Collections.Generic;
using System.Text;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Encoder;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using LdoeClient.Network;

namespace Assets.Core.Manager.Requests.Socket
{
    public class SocketRequest : Request, ISocketRequest
    {
        protected string _response;
        protected string _error;
        protected bool _isComplete;
        private RequestStatus _status = RequestStatus.Unspecified;

        protected static bool SoftFreezed { get; private set; }
        public Message Message { get; protected set; }
        public ICallbacks Callbacks { get; }

        public SocketRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            Callbacks = new ConsoleSender(SendCompleted, SendDataError);
        }

        protected virtual void SendCompleted(IValue value)
        {
            Dictionary<string, IValue> dict = new Dictionary<string, IValue>();
            dict["result"] = value;
            dict["completed"] = new BoolValue(true);
            _response = Encoding.UTF8.GetString(new JsonEncoder().Encode(new DictionaryValue(dict)));
            _status = RequestStatus.Ack;
            _isComplete = true;
        }

        protected virtual void SendDataError(IValue value)
        {
            _error = value.AsString();
            AnalyticsManager.TrackClientError(GetType().ToString(), value.ToString());
            _status = RequestStatus.Fail;
            _isComplete = true;
        }

        public virtual bool CheckFail(string uid)
        {
            return false;
        }

        public override void Load()
        {
        }

        public override bool CheckLoaded(double deltaTime)
        {
            return _isComplete;
        }

        public override string GetResponse()
        {
            return _response;
        }

        public override string GetError()
        {
            return _error;
        }

        public override RequestStatus GetStatus()
        {
            return _status;
        }

        protected override void OnFinish()
        {
            if (_callbackError != null)
            {
                _callbackError(this, GetError());
            }
            if (_callback != null)
            {
                _callback(this, GetResponse());
            }
        }

        public override string GetErrorResponse()
        {
            return _response;
        }

        public virtual string GetErrorFail()
        {
            return "{\"error\": \"socket_error\"}";
        }

        public static void Freeze()
        {
            SoftFreezed = true;
        }

        public static void Unfreeze()
        {
            SoftFreezed = false;
        }

        public static bool IsFreezed()
        {
            return SoftFreezed;
        }

        private static void ResetStatics()
        {
            SoftFreezed = false;
        }
    }
}
