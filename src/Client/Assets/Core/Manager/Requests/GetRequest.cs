using System;
using System.Collections.Generic;
using System.Text;
using Extensions;
using UnityEngine.Networking;

namespace Assets.Core.Manager.Requests
{
    public class GetRequest : Request
    {
        private readonly IDictionary<string, string> _headers;
        private UnityWebRequest _request;
        private UnityWebRequestAsyncOperation _www;

        public GetRequest(string url, string requestId, IDictionary<string, string> headers, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime = 0f)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            _headers = headers ?? EmptyRawStrings.Default;
        }

        public override void Load()
        {
            string url = Url;
            if (_param.Count > 0)
            {
                url = url + "?" + GetParam();
            }
            _time = 0.0;
            _request = UnityWebRequest.Get(url);
            _request.timeout = (int)MaxTimeOut;
            foreach (KeyValuePair<string, string> header in _headers)
            {
                _request.SetRequestHeader(header.Key, header.Value);
            }
            _www = _request.SendWebRequest();
        }

        private string GetParam()
        {
            StringBuilder sb = new StringBuilder();
            int count = _param.Count;
            int index = 0;
            foreach (KeyValuePair<string, string> kvp in _param)
            {
                sb.Append(kvp.Key);
                sb.Append("=");
                sb.Append(kvp.Value);
                index++;
                if (index < count)
                {
                    sb.Append("&");
                }
            }
            return sb.ToString();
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

        private bool CallTimeOut()
        {
            _isTimeOut = true;
            return true;
        }

        public override string GetResponse()
        {
            if (_isTimeOut || _request == null || CheckError())
            {
                return string.Empty;
            }
            return _request.downloadHandler.text;
        }

        public override string GetError()
        {
            if (_isTimeOut || _request == null)
            {
                return _lostConncetion;
            }
            if (CheckError())
            {
                AnalyticsManager.TrackClientError("get_request::" + Url + "::" + _request.error, _request.error);
                return _request.error;
            }
            return string.Empty;
        }

        public override string GetErrorResponse()
        {
            if (_request == null)
            {
                return string.Empty;
            }
            return _request.downloadHandler.text;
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
            if (_callback != null)
            {
                _callback(this, GetResponse());
            }
        }
    }
}
