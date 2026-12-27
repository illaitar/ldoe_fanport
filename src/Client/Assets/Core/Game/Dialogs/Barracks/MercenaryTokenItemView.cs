// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryTokenItemView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class MercenaryTokenItemView : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image icon;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText amount;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button button;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGameObject stateGroup;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Models.Model.Mercenaries.Token.IMercenaryToken _currentToken;
        public event global::System.Action<global::Assets.Core.Game.Dialogs.Barracks.MercenaryTokenItemView, global::Models.Model.Mercenaries.Token.IMercenaryToken> OnSelectToken;

        // PORTED_RVA: 0x52bfb04
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
            button.onClick.AddListener(OnClickHandler);
        }

        // PORTED_RVA: 0x52bfbac
        public void SetToken(global::Models.Model.Mercenaries.Token.IMercenaryToken mercenaryToken)
        {
            _currentToken = mercenaryToken;
            amount.text = mercenaryToken.Amount.ToString();
            if (!_manager.References.NewMercenariesDescription.Tokens.TryGetValue(mercenaryToken.Id, out global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryTokenDescription description))
            {
                throw new global::System.Exception("There is no token description. Id " + mercenaryToken.Id);
            }
            icon.sprite = _manager.LoadManager.GetSprite(description.Icon);
        }

        // PORTED_RVA: 0x52bfe0c
        public void SetSelected(bool fireEvents = false)
        {
            stateGroup.State = 1;
            if (fireEvents)
            {
                OnSelectToken?.Invoke(this, _currentToken);
            }
        }

        // PORTED_RVA: 0x52bfe70
        public void SetUnSelected()
        {
            stateGroup.State = 0;
        }

        // PORTED_RVA: 0x52bfe90
        public void Clear()
        {
            button.onClick.RemoveListener(OnClickHandler);
            OnSelectToken = null;
        }

        // PORTED_RVA: 0x52bff30
        private void OnClickHandler()
        {
            OnSelectToken?.Invoke(this, _currentToken);
        }

        public MercenaryTokenItemView() { }
    }
}
