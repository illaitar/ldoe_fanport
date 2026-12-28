// PORTED_CLASS: Assets.Core.Game.News.NewsInfoLoader
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections;
using Assets.Assets.Core.Game.Dialogs.News;
using UnityEngine;
using UnityEngine.Networking;

namespace Assets.Core.Game.News
{
    public class NewsInfoLoader
    {
        private const string _newsListUrl = "http://news.ldoe.kefir.games/news/index.json";
        private RemoteNewsData _remoteNewsData;
        private NewsInfoLoaderBehaviour _behaviour;

        // PORTED_RVA: 0x4877844
        // PORTED_RVA: 0x48778f4
        public event Action<RemoteNewsData> OnSuccess;

        // PORTED_RVA: 0x48779a4
        // PORTED_RVA: 0x4877a40
        public event Action OnFailure;

        // PORTED_RVA: 0x4877adc
        // PORTED_RVA: 0x4877b78
        public event Action OnStartLoad;

        // PORTED_RVA: 0x487783c
        public RemoteNewsData RemoteNewsData => _remoteNewsData;

        // PORTED_RVA: 0x4877c14
        public void Load()
        {
            StopLoadCoroutine();
            _behaviour = new GameObject("news_info_loader").AddComponent<NewsInfoLoaderBehaviour>();
            _behaviour.StartCoroutine(LoadRemoteNewsData());
        }

        // PORTED_RVA: 0x4877edc
        public void Dispose()
        {
            StopLoadCoroutine();
        }

        // PORTED_RVA: 0x4877d6c
        private void StopLoadCoroutine()
        {
            if (_behaviour != null)
            {
                _behaviour.StopAllCoroutines();
                UnityEngine.Object.Destroy(_behaviour.gameObject);
                _behaviour = null;
            }
        }

        // PORTED_RVA: 0x4877e70
        private IEnumerator LoadRemoteNewsData()
        {
            OnStartLoad?.Invoke();
            using (UnityWebRequest www = UnityWebRequest.Get(_newsListUrl))
            {
                UnityWebRequestAsyncOperation op;
                try
                {
                    op = www.SendWebRequest();
                }
                catch (InvalidOperationException)
                {
                    CallOnFailure();
                    yield break;
                }
                yield return op;
                if (www.result != UnityWebRequest.Result.Success)
                {
                    CallOnFailure();
                }
                else
                {
                    _remoteNewsData = NewsDataJsonParser.Parse(www.downloadHandler.text);
                    if (_remoteNewsData == null)
                    {
                        CallOnFailure();
                    }
                    else
                    {
                        CallOnSuccess(_remoteNewsData);
                    }
                }
            }
        }

        // PORTED_RVA: 0x4877f08
        private void CallOnSuccess(RemoteNewsData remoteNewsData)
        {
            OnSuccess?.Invoke(remoteNewsData);
        }

        // PORTED_RVA: 0x4877f24
        private void CallOnFailure()
        {
            OnFailure?.Invoke();
        }

        // PORTED_RVA: 0x4877f40
        public NewsInfoLoader()
        {
        }
    }
}
