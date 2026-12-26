using System;
using System.Collections.Generic;
using System.IO;

namespace Assets.Core.Manager.Requests
{
    public class SystemFileRequest : Request
    {
        private string _result;

        public SystemFileRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError)
            : base(url, requestId, param, callback, callbackError, 0f)
        {
        }

        public override void Load()
        {
            _result = File.ReadAllText(Url);
        }

        public override bool CheckLoaded(double deltaTime)
        {
            return true;
        }

        public override string GetResponse()
        {
            return _result;
        }

        public override string GetError()
        {
            return string.Empty;
        }

        public override string GetErrorResponse()
        {
            return _result;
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
    }
}
