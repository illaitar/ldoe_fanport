// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.UiController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.MainUI.HealthBar;
using Assets.Core.Manager;
using Framework.Legacy.Core.Either;

namespace Assets.Core.Game.Battle.Gui.MainUI
{
    public abstract class UiController : ControllerBase
    {
        private readonly Dictionary<string, ControllerBase> _uiItems;

        // PORTED_RVA: 0x4ccb6cc
        public bool IsInitialized { get; protected set; }

        // PORTED_RVA: 0x4ccb6dc
        public TweenAnimatedImageContainer ReviveIcon { get; protected set; }

        // PORTED_RVA: 0x68cc46c
        public IEither<bool, T> TryGetUiItem<T>(string itemId) where T : ControllerBase
        {
            if (_uiItems.TryGetValue(itemId, out ControllerBase item))
            {
                return new Right<bool, T>((T)item);
            }

            return new Left<bool, T>(false);
        }

        // PORTED_RVA: 0x4ccb6ec
        protected void AddUiItem(string itemId, ControllerBase item)
        {
            _uiItems.Add(itemId, item);
        }

        public abstract void Init(GameManager manager, BattleController battleController);
        public abstract void CallUpdate();
        public abstract void SetActiveState(bool state);
        public abstract void SetAlpha(float alpha);
        public abstract void AnimateShow(float time);
        public abstract void AnimateShow(float time, float delay);
        public abstract void AnimateHide(float time);
        public abstract void AnimateHide(float time, float delay);
        public abstract void OnPlayerDead();

        // PORTED_RVA: 0x4ccb754
        public override void Dispose()
        {
            _uiItems.Clear();
        }

        // PORTED_RVA: 0x4ccb7a4
        protected UiController()
        {
            _uiItems = new Dictionary<string, ControllerBase>();
        }
    }
}
