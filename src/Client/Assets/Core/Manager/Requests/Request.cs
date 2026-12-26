using System;
using System.Collections.Generic;
using Assets.Core.Manager.Requests.Socket;
using Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Manager.Requests
{
    public abstract class Request : Awaiter<Request>
    {
        protected const string _lostConncetion = "lost_connection";
        protected readonly IDictionary<string, string> _param;
        protected Action<Request, string> _callback;
        protected Action<Request, string> _callbackError;
        protected double MaxTimeOut = 60.0;
        protected bool _isTimeOut;
        protected double _time;

        public IDictionary<string, string> Param => _param;
        public double MaxTime { get; }
        public string Url { get; }
        public string RequestId { get; }

        protected Request(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime)
        {
            if (maxTime != 0f)
            {
                MaxTimeOut = maxTime;
            }
            MaxTime = maxTime;
            _callback = callback;
            _callbackError = callbackError;
            _param = param ?? (IDictionary<string, string>)EmptyRawStrings.Default;
            RequestId = requestId;
            Url = url + RequestId;
        }

        public void CallFinish()
        {
            OnFinish();
            Complete(this);
        }

        public virtual RequestStatus GetStatus()
        {
            return RequestStatus.Unspecified;
        }

        public virtual long GetResponseCode()
        {
            return 0L;
        }

        public abstract void Load();
        public abstract bool CheckLoaded(double deltaTime);
        public abstract string GetResponse();
        public abstract string GetErrorResponse();
        public abstract string GetError();
        protected abstract void OnFinish();
    }
}
