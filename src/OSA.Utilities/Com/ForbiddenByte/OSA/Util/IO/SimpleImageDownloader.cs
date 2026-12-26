// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Util.IO
{
    public class SimpleImageDownloader : global::UnityEngine.MonoBehaviour
    {
        public class Request
        {
            public string url;
            public global::System.Action<global::Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader.Result> onDone;
            public global::System.Action onError;

            // PORTED_RVA: 0x9042100
            public Request()
            {
            }
        }

        public class Result
        {
            private global::UnityEngine.Networking.UnityWebRequest _UsedRequest;

            // PORTED_RVA: 0x9042b7c
            public Result(global::UnityEngine.Networking.UnityWebRequest www)
            {
                _UsedRequest = www;
            }

            // PORTED_RVA: 0x904284c
            public global::UnityEngine.Texture2D CreateTextureFromReceivedData()
            {
                return global::UnityEngine.Networking.DownloadHandlerTexture.GetContent(_UsedRequest);
            }
        }

        private static global::Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader _Instance;
        private const int DEFAULT_MAX_CONCURRENT_REQUESTS = 20;
        private global::System.Collections.Generic.List<global::Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader.Request> _QueuedRequests = new global::System.Collections.Generic.List<global::Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader.Request>();
        private global::System.Collections.Generic.List<global::Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader.Request> _ExecutingRequests = new global::System.Collections.Generic.List<global::Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader.Request>();
        private global::UnityEngine.WaitForSeconds _Wait1Sec = new global::UnityEngine.WaitForSeconds(1f);

        // PORTED_RVA: 0x9042108
        public static global::Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader Instance
        {
            get
            {
                if (_Instance == null)
                    _Instance = new global::UnityEngine.GameObject(typeof(global::Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader).Name).AddComponent<global::Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader>();
                return _Instance;
            }
        }

        public int MaxConcurrentRequests { get; set; }

        // PORTED_RVA: 0x90428fc
        private global::System.Collections.IEnumerator Start()
        {
            if (MaxConcurrentRequests == 0)
                MaxConcurrentRequests = DEFAULT_MAX_CONCURRENT_REQUESTS;

            while (true)
            {
                if (_ExecutingRequests.Count < MaxConcurrentRequests)
                {
                    int lastIndex = _QueuedRequests.Count - 1;
                    if (lastIndex >= 0)
                    {
                        var request = _QueuedRequests[lastIndex];
                        _QueuedRequests.RemoveAt(lastIndex);
                        StartCoroutine(DownloadCoroutine(request));
                    }
                    yield return null;
                }
                else
                {
                    yield return _Wait1Sec;
                }
            }
        }

        // PORTED_RVA: 0x9042990
        private void OnDestroy()
        {
            _Instance = null;
        }

        // PORTED_RVA: 0x9042258
        public void Enqueue(global::Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader.Request request)
        {
            _QueuedRequests.Add(request);
        }

        // PORTED_RVA: 0x90429e4
        private global::System.Collections.IEnumerator DownloadCoroutine(global::Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader.Request request)
        {
            _ExecutingRequests.Add(request);
            var www = global::UnityEngine.Networking.UnityWebRequestTexture.GetTexture(request.url);
            yield return www.SendWebRequest();

            if (string.IsNullOrEmpty(www.error))
            {
                if (request.onDone != null)
                    request.onDone(new global::Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader.Result(www));
            }
            else
            {
                if (request.onError != null)
                    request.onError();
            }

            www.Dispose();
            _ExecutingRequests.Remove(request);
        }

        // PORTED_RVA: 0x9042a94
        public SimpleImageDownloader()
        {
        }
    }
}
