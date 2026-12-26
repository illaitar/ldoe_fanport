using System;
using System.Collections.Generic;
using Extensions;
using UnityEngine.Networking;

namespace Assets.Core.Manager.Requests
{
    public class RawRESTRequest : Request
    {
        private readonly RESTRequestType _type;
        private readonly byte[] _body;
        private UnityWebRequest _request;
        private UnityWebRequestAsyncOperation _www;
        private readonly IDictionary<string, string> _headers;

        public RawRESTRequest(RESTRequestType type, string url, string requestId, byte[] body, IDictionary<string, string> headers, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime = 0f)
            : base(url, requestId, null, callback, callbackError, maxTime)
        {
            _body = body;
            _type = type;
            _headers = headers ?? EmptyRawStrings.Default;
            MaxTimeOut = 300.0;
        }

        public override void Load()
        {
            _time = 0.0;
            string method = GetMethod();
            if (_type == RESTRequestType.GET)
            {
                _request = UnityWebRequest.Get(Url);
            }
            else
            {
                UploadHandlerRaw uploadHandler = (_body == null || _body.Length < 1) ? null : new UploadHandlerRaw(_body);
                _request = new UnityWebRequest(Url, method, new DownloadHandlerBuffer(), uploadHandler);
            }
            foreach (KeyValuePair<string, string> header in _headers)
            {
                _request.SetRequestHeader(header.Key, header.Value);
            }
            _request.timeout = (int)MaxTimeOut;
            _www = _request.SendWebRequest();
        }

        private string GetMethod()
        {
            if (_type == RESTRequestType.GET)
            {
                return "GET";
            }
            return _type == RESTRequestType.DELETE ? "DELETE" : "POST";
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
                AnalyticsManager.TrackClientError("post_request::" + Url + "::" + _request.error, _request.error);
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

        public override long GetResponseCode()
        {
            if (_request == null)
            {
                return 0L;
            }
            return _request.responseCode;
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
