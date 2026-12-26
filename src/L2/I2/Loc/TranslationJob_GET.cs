// PORTED_CLASS: I2.Loc.TranslationJob_GET

using System.Collections.Generic;
using System.Text;
using UnityEngine.Networking;

namespace I2.Loc
{
    public class TranslationJob_GET : TranslationJob_WWW
    {
        private Dictionary<string, TranslationQuery> _requests;
        private GoogleTranslation.fnOnTranslationReady _OnTranslationReady;
        private List<string> mQueries;
        public string mErrorMessage;

        // PORTED_RVA: 0x8c77d08
        public TranslationJob_GET(Dictionary<string, TranslationQuery> requests, GoogleTranslation.fnOnTranslationReady OnTranslationReady)
        {
            _requests = requests;
            _OnTranslationReady = OnTranslationReady;
            mQueries = GoogleTranslation.ConvertTranslationRequest(requests, true);
            GetState();
        }

        // PORTED_RVA: 0x8c77dbc
        private void ExecuteNextQuery()
        {
            if (mQueries.Count == 0)
            {
                mJobState = eJobState.Succeeded;
                return;
            }
            int idx = mQueries.Count - 1;
            string query = mQueries[idx];
            mQueries.RemoveAt(idx);
            string url = LocalizationManager.GetWebServiceURL(null) + "?action=Translate&list=" + query;
            www = UnityWebRequest.Get(url);
            I2Utils.SendWebRequest(www);
        }

        // PORTED_RVA: 0x8c77ef0
        public override eJobState GetState()
        {
            if (www != null && www.isDone)
            {
                ProcessResult(www.downloadHandler.data, www.error);
                www.Dispose();
                www = null;
            }
            if (www == null)
            {
                ExecuteNextQuery();
            }
            return mJobState;
        }

        // PORTED_RVA: 0x8c77f9c
        public void ProcessResult(byte[] bytes, string errorMsg)
        {
            if (string.IsNullOrEmpty(errorMsg))
            {
                string wwwText = Encoding.UTF8.GetString(bytes, 0, bytes.Length);
                errorMsg = GoogleTranslation.ParseTranslationResult(wwwText, _requests);
                if (string.IsNullOrEmpty(errorMsg))
                {
                    if (_OnTranslationReady != null)
                    {
                        _OnTranslationReady(_requests, null);
                    }
                    return;
                }
            }
            mJobState = eJobState.Failed;
            mErrorMessage = errorMsg;
        }
    }
}
