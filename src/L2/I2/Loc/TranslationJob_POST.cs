// PORTED_CLASS: I2.Loc.TranslationJob_POST

using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace I2.Loc
{
    public class TranslationJob_POST : TranslationJob_WWW
    {
        private Dictionary<string, TranslationQuery> _requests;
        private GoogleTranslation.fnOnTranslationReady _OnTranslationReady;

        // PORTED_RVA: 0x8c780b4
        public TranslationJob_POST(Dictionary<string, TranslationQuery> requests, GoogleTranslation.fnOnTranslationReady OnTranslationReady)
        {
            _requests = requests;
            _OnTranslationReady = OnTranslationReady;
            List<string> data = GoogleTranslation.ConvertTranslationRequest(requests, false);
            WWWForm form = new WWWForm();
            form.AddField("action", "Translate");
            form.AddField("list", data[0]);
            www = UnityWebRequest.Post(LocalizationManager.GetWebServiceURL(null), form);
            I2Utils.SendWebRequest(www);
        }

        // PORTED_RVA: 0x8c784d0
        public override eJobState GetState()
        {
            if (www != null && www.isDone)
            {
                ProcessResult(www.downloadHandler.data, www.error);
                www.Dispose();
                www = null;
            }
            return mJobState;
        }

        // PORTED_RVA: 0x8c7856c
        public void ProcessResult(byte[] bytes, string errorMsg)
        {
            if (!string.IsNullOrEmpty(errorMsg))
            {
                mJobState = eJobState.Failed;
                return;
            }
            string wwwText = Encoding.UTF8.GetString(bytes, 0, bytes.Length);
            errorMsg = GoogleTranslation.ParseTranslationResult(wwwText, _requests);
            if (_OnTranslationReady != null)
            {
                _OnTranslationReady(_requests, errorMsg);
            }
            mJobState = eJobState.Succeeded;
        }
    }
}
