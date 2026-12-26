using System;
using UnityEngine;

namespace Assets.Core.Manager
{
    [Serializable]
    public struct SplashScreenItem
    {
        [SerializeField]
        private long _startTs;
        [SerializeField]
        private long _endTs;
        [SerializeField]
        private string _addressablesImage;

        public string AddressablesImage => _addressablesImage;

        public bool IsAvailable(double ts)
        {
            return ts >= _startTs && ts < _endTs;
        }
    }
}
