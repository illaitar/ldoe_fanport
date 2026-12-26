// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.GlobalMapPointContainer
using System;
using Assets.Core.Any;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public class GlobalMapPointContainer : MonoBehaviour, IGlobalMapPointContainer
    {
        [SerializeField]
        protected GameObject _root;

        [Space]
        [SerializeField]
        protected Button _button;

        [SerializeField]
        protected FollowPoint _followPoint;

        // PORTED_RVA: 0x4858a94
        // PORTED_RVA: 0x4858b30
        public event Action OnClick;

        // PORTED_RVA: 0x4858bcc
        public Button Button => _button;

        // PORTED_RVA: 0x4858bd4
        public FollowPoint FollowPoint => _followPoint;

        // PORTED_RVA: 0x4858bdc
        public void Init(Canvas canvas, Camera targetCamera)
        {
            _followPoint.Init(canvas, targetCamera);
            _button.onClick.AddListener(CallOnClick);
        }

        // PORTED_RVA: 0x4858c94
        public void SetActive(bool active)
        {
            _root.SetSafeActive(active);
            if (!active)
            {
                _followPoint.Stop();
            }
        }

        // PORTED_RVA: 0x4858cdc
        public void SetMarkerActive(bool active)
        {
        }

        // PORTED_RVA: 0x4858ce0
        public void SetUserName(string userName)
        {
        }

        // PORTED_RVA: 0x4858ce4
        public void Follow(Vector3 position)
        {
            _followPoint.Follow(position);
        }

        // PORTED_RVA: 0x4858cfc
        private void CallOnClick()
        {
            OnClick?.Invoke();
        }

        // PORTED_RVA: 0x4856ba0
        public GlobalMapPointContainer()
        {
        }
    }
}
