// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.IO.RemoteImageBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Util.IO
{
    [global::UnityEngine.RequireComponent(typeof(global::UnityEngine.UI.RawImage))]
    public class RemoteImageBehaviour : global::UnityEngine.MonoBehaviour
    {
        public delegate void LoadCompleteDelegate(bool fromCache, bool success);

        [global::UnityEngine.TooltipAttribute("If not assigned, will try to find it in this game object")]
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.RawImage _RawImage;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Texture2D _LoadingTexture;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Texture2D _ErrorTexture;
        private string _CurrentRequestedURL;
        private bool _DestroyPending;
        private global::UnityEngine.Texture2D _Texture;
        private global::Com.ForbiddenByte.OSA.Util.IO.Pools.IPool _Pool;

        // PORTED_RVA: 0x9041cc4
        public void InitializeWithPool(global::Com.ForbiddenByte.OSA.Util.IO.Pools.IPool pool)
        {
            _Pool = pool;
        }

        // PORTED_RVA: 0x9041ccc
        private void Awake()
        {
            if (!_RawImage)
                _RawImage = GetComponent<global::UnityEngine.UI.RawImage>();
        }

        // PORTED_RVA: 0x9041d6c
        public void Load(string imageURL, bool loadCachedIfAvailable = true, global::Com.ForbiddenByte.OSA.Util.IO.RemoteImageBehaviour.LoadCompleteDelegate onCompleted = default, global::System.Action onCanceled = default)
        {
            bool sameUrl = _CurrentRequestedURL == imageURL;
            _CurrentRequestedURL = imageURL;

            if (loadCachedIfAvailable)
            {
                if (sameUrl)
                {
                    if (_Texture != null)
                    {
                        _RawImage.texture = _Texture;
                        if (onCompleted != null)
                            onCompleted(true, true);
                        return;
                    }
                }
                else if (_Pool != null)
                {
                    var cached = _Pool.Get(imageURL) as global::UnityEngine.Texture2D;
                    if (cached)
                    {
                        _Texture = cached;
                        _CurrentRequestedURL = imageURL;
                        _RawImage.texture = _Texture;
                        if (onCompleted != null)
                            onCompleted(true, true);
                        return;
                    }
                }
            }

            _RawImage.texture = _LoadingTexture;
            var request = new global::Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader.Request
            {
                url = imageURL,
                onDone = result =>
                {
                    if (_DestroyPending || imageURL != _CurrentRequestedURL)
                    {
                        if (onCanceled != null)
                            onCanceled();
                        return;
                    }

                    if (_Pool == null)
                    {
                        if (_Texture)
                            DisposeTexture(_Texture);
                        _Texture = result.CreateTextureFromReceivedData();
                    }
                    else
                    {
                        var pooled = _Pool.Get(imageURL);
                        if (pooled != null)
                        {
                            _Texture = pooled as global::UnityEngine.Texture2D;
                        }
                        else
                        {
                            _Texture = result.CreateTextureFromReceivedData();
                            _Pool.Put(imageURL, _Texture);
                        }
                    }

                    _RawImage.texture = _Texture;
                    if (onCompleted != null)
                        onCompleted(false, true);
                },
                onError = () =>
                {
                    if (_DestroyPending || imageURL != _CurrentRequestedURL)
                    {
                        if (onCanceled != null)
                            onCanceled();
                        return;
                    }

                    _RawImage.texture = _ErrorTexture;
                    if (onCompleted != null)
                        onCompleted(false, false);
                }
            };

            global::Com.ForbiddenByte.OSA.Util.IO.SimpleImageDownloader.Instance.Enqueue(request);
        }

        // PORTED_RVA: 0x9042304
        private void OnDestroy()
        {
            _DestroyPending = true;
            if (_Pool == null && _Texture)
                DisposeTexture(_Texture);
        }

        // PORTED_RVA: 0x9042388
        private void DisposeTexture(global::UnityEngine.Texture2D texture)
        {
            global::UnityEngine.Object.Destroy(texture);
        }

        // PORTED_RVA: 0x9042458
        public RemoteImageBehaviour()
        {
        }
    }
}
