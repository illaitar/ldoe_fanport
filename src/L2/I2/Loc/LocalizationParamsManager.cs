// PORTED_CLASS: I2.Loc.LocalizationParamsManager
using System;
using System.Collections.Generic;
using UnityEngine;

namespace I2.Loc
{
    public class LocalizationParamsManager : MonoBehaviour, ILocalizationParamsManager
    {
        [Serializable]
        public struct ParamValue
        {
            public string Name;
            public string Value;
        }

        [SerializeField]
        public List<ParamValue> _Params = new List<ParamValue>();
        public bool _IsGlobalManager;

        // PORTED_RVA: 0x8c92af4
        public string GetParameterValue(string ParamName)
        {
            if (_Params != null)
            {
                for (int i = 0, imax = _Params.Count; i < imax; ++i)
                {
                    if (_Params[i].Name == ParamName)
                    {
                        return _Params[i].Value;
                    }
                }
            }
            return null;
        }

        // PORTED_RVA: 0x8c92bb8
        public void SetParameterValue(string ParamName, string ParamValue, bool localize = true)
        {
            bool set = false;
            for (int i = 0, imax = _Params.Count; i < imax; ++i)
            {
                if (_Params[i].Name == ParamName)
                {
                    LocalizationParamsManager.ParamValue temp = _Params[i];
                    temp.Value = ParamValue;
                    _Params[i] = temp;
                    set = true;
                    break;
                }
            }
            if (!set)
            {
                _Params.Add(new LocalizationParamsManager.ParamValue { Name = ParamName, Value = ParamValue });
            }
            if (localize)
            {
                OnLocalize();
            }
        }

        // PORTED_RVA: 0x8c92d84
        public void OnLocalize()
        {
            Localize loc = GetComponent<Localize>();
            if (loc != null)
            {
                loc.OnLocalize(true);
            }
        }

        // PORTED_RVA: 0x8c92e38
        public virtual void OnEnable()
        {
            if (_IsGlobalManager)
            {
                DoAutoRegister();
            }
        }

        // PORTED_RVA: 0x8c92e48
        public void DoAutoRegister()
        {
            if (!LocalizationManager.ParamManagers.Contains(this))
            {
                LocalizationManager.ParamManagers.Add(this);
                LocalizationManager.LocalizeAll(true);
            }
        }

        // PORTED_RVA: 0x8c92f70
        public void OnDisable()
        {
            LocalizationManager.ParamManagers.Remove(this);
        }

        // PORTED_RVA: 0x8c92ff0
        public LocalizationParamsManager()
        {
        }
    }
}
