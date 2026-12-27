// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.AmountMercenaryTokenItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Barracks
{
    public sealed class AmountMercenaryTokenItemController : global::Assets.Core.Game.Dialogs.Barracks.MercenaryTokenItemController
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _zeroAmountState;

        // PORTED_RVA: 0x52be2f0
        protected override void UpdateAmount()
        {
            var token = _manager.Player.NewMercenaries.GetMercenaryToken(SyncTokenDescription.Id);
            int amount = token.IsRight ? (int)token.AsRight.Amount : 0;
            _amount.text = amount.ToString();
            _zeroAmountState.State = amount > 0 ? 1 : 0;
        }

        public AmountMercenaryTokenItemController() { }
    }
}
