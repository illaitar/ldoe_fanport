using System;
using System.Collections.Generic;
using UnityEngine.Networking;

namespace Assets.Core.Manager.Requests
{
    public class GetByteRequest : Request
    {
        private readonly Action<byte[]> _callbackBytes;
        private UnityWebRequest _request;
        private UnityWebRequestAsyncOperation _www;

        public GetByteRequest(string url, Action<byte[]> callback, Action<Request, string> callbackError, float maxTime = 0f)
            : base(url, "", null, null, callbackError, maxTime)
        {
            _callbackBytes = callback;
        }

        public override void Load()
        {
            _time = 0.0;
            _request = UnityWebRequest.Get(Url);
            _request.timeout = (int)MaxTimeOut;
            _www = _request.SendWebRequest();
        }

        public override bool CheckLoaded(double deltaTime)
        {
            _time += deltaTime;
            try
            {
                if (_www == null)
                {
                    return CallTimeOut();
                }
                return _www.isDone;
            }
            catch (Exception)
            {
                return CallTimeOut();
            }
        }

        public override string GetResponse()
        {
            if (_isTimeOut || _request == null || CheckError())
            {
                return string.Empty;
            }
            return _request.downloadHandler.text;
        }

        public override string GetErrorResponse()
        {
            if (_request == null)
            {
                return string.Empty;
            }
            return _request.downloadHandler.text;
        }

        private bool CallTimeOut()
        {
            _isTimeOut = true;
            return true;
        }

        public override string GetError()
        {
            if (_isTimeOut || _request == null)
            {
                return _lostConncetion;
            }
            if (CheckError())
            {
                AnalyticsManager.TrackClientError("byte_request::" + Url + "::" + _request.error, _request.error);
                return _request.error;
            }
            return string.Empty;
        }

        public byte[] GetByteResponse()
        {
            if (_request == null || _isTimeOut || CheckError())
            {
                return null;
            }
            return _request.downloadHandler.data;
        }

        public Dictionary<string, string> GetResponseHeaders()
        {
            if (_request == null)
            {
                return new Dictionary<string, string>();
            }
            return _request.GetResponseHeaders() ?? new Dictionary<string, string>();
        }

        public string GetAbsoluteUri()
        {
            if (_request == null)
            {
                return "";
            }
            return _request.uri.AbsoluteUri;
        }

        private bool CheckError()
        {
            return _request.isNetworkError || _request.result == UnityWebRequest.Result.ProtocolError;
        }

        protected override void OnFinish()
        {
            if (_callbackError != null)
            {
                _callbackError(this, GetError());
            }
            if (_callbackBytes != null)
            {
                _callbackBytes(GetByteResponse());
            }
        }
    }
}
