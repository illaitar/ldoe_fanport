// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.NewMercenaryPerkController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

using Assets.Core.Extensions;

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class NewMercenaryPerkController : global::Assets.Core.Game.ControllerBase, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _rootGo;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGroup _perkState;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _icon;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.RectTransform _rect;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Animation _animation;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryPerkDescription _description;
        private bool _perkUnlocked;
        private global::System.Action _onPerkClick;

        // PORTED_RVA: 0x52b6044
        public void Init(global::Assets.Core.Manager.GameManager manager, global::System.Action onPerkClick)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _onPerkClick = onPerkClick;
        }

        // PORTED_RVA: 0x52b8758
        public void Setup(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryPerkDescription description)
        {
            _description = description;
            _rootGo.SetSafeActive(true);
            _icon.sprite = _manager.LoadManager.GetSprite(_description.Icon);
            _perkUnlocked = _description.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            _perkState.State = _perkUnlocked ? 1 : 0;
        }

        // PORTED_RVA: 0x52b83d0
        public void UpdateViewState()
        {
            if (_perkUnlocked || _description == null)
            {
                return;
            }
            _perkUnlocked = _description.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            if (_perkUnlocked)
            {
                StartCoroutine(UnlockAnimation());
            }
        }

        // PORTED_RVA: 0x52be088
        private global::System.Collections.IEnumerator UnlockAnimation()
        {
            _animation.PlayFromStart();
            yield return _animation.WaitForPlaying();
            _perkState.State = 1;
        }

        // PORTED_RVA: 0x52b86e0
        public void Clear()
        {
            StopAllCoroutines();
            _animation.Reset();
            _animation.Stop();
            Hide();
            _description = null;
            _perkState.State = 0;
            _perkUnlocked = false;
        }

        // PORTED_RVA: 0x52be11c
        private void Hide()
        {
            _rootGo.SetSafeActive(false);
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x52be15c
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            if (_description == null)
            {
                return;
            }
            _onPerkClick?.Invoke();
        }

        // PORTED_RVA: 0x52be180
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            _onPerkClick = null;
            Clear();
        }

        public NewMercenaryPerkController() { }
    }
}
