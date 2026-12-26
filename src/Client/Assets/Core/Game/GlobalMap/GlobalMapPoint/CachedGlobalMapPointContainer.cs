// PORTED_CLASS: Assets.Core.Game.GlobalMap.GlobalMapPoint.CachedGlobalMapPointContainer
using System;
using Assets.Core.Any;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.GlobalMap.GlobalMapPoint
{
    public abstract class CachedGlobalMapPointContainer : SinglePoolItemController, IGlobalMapPointContainer
    {
        [SerializeField]
        protected GameObject _root;

        [Space]
        [SerializeField]
        protected Button _button;

        [SerializeField]
        protected FollowPoint _followPoint;

        // PORTED_RVA: 0x4855acc
        // PORTED_RVA: 0x4855b68
        public event Action OnClick;

        // PORTED_RVA: 0x4855c04
        public new void ManagerInit(GameManager manager)
        {
            base.ManagerInit(manager);
        }

        // PORTED_RVA: 0x4855c0c
        public void Init(Canvas canvas, Camera targetCamera)
        {
            _followPoint.Init(canvas, targetCamera);
            _button.onClick.AddListener(CallOnClick);
        }

        // PORTED_RVA: 0x4855cc4
        public void SetActive(bool active)
        {
            _root.SetSafeActive(active);
            if (!active)
            {
                _followPoint.Stop();
            }
        }

        // PORTED_RVA: 0x4855d0c
        public void SetMarkerActive(bool active)
        {
        }

        // PORTED_RVA: 0x4855d10
        public void SetUserName(string userName)
        {
        }

        // PORTED_RVA: 0x4855d14
        public void Follow(Vector3 position)
        {
            _followPoint.Follow(position);
        }

        // PORTED_RVA: 0x4855d2c
        private void CallOnClick()
        {
            OnClick?.Invoke();
        }

        // PORTED_RVA: 0x4855d48
        protected CachedGlobalMapPointContainer()
        {
        }
    }
}
