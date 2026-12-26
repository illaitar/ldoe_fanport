using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace Assets.Core.Manager.Requests
{
    public class PostRequest : Request
    {
        private UnityWebRequest _request;
        private UnityWebRequestAsyncOperation _www;

        public PostRequest(string url, string requestId, Dictionary<string, string> param, Action<Request, string> callback, Action<Request, string> callbackError, float maxTime = 0f)
            : base(url, requestId, param, callback, callbackError, maxTime)
        {
            MaxTimeOut = 300.0;
        }

        public override void Load()
        {
            _time = 0.0;
            WWWForm form = new WWWForm();
            foreach (KeyValuePair<string, string> kvp in _param)
            {
                form.AddField(kvp.Key, kvp.Value);
            }
            _request = UnityWebRequest.Post(Url, form);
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
