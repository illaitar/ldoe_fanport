using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Manager
{
    [Serializable]
    public struct SplashScreenSettings
    {
        [SerializeField]
        private string _defaultSplashScreen;
        [SerializeField]
        private List<SplashScreenItem> _splashScreens;

        public string DefaultSplashScreen => _defaultSplashScreen;
        public IEnumerable<SplashScreenItem> SplashScreens => _splashScreens;
    }
}
