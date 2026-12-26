// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseProcessLocationActionView`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.LootObjects;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public abstract class UseProcessLocationActionView<T, TViewDescription> : LocationActionView<T, TViewDescription>
        where T : ILocationAction
        where TViewDescription : LocationActionViewDescriptionBase
    {
        protected string UnlockSound;
        protected float LootProgressBarScale;
        protected Vector3 LootProgressBarOffset;
        private ISoundUnit _processSound;
        private LootChestProgressBarController _progressBar;

        // PORTED_RVA: 0x7cf30d0
        protected UseProcessLocationActionView(GameManager manager, BattleController battleController, T action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x7cf30e0
        protected override void OnInit()
        {
            base.OnInit();
            OnStart();
            if (Action.CurrentStatus != LocationActionStatus.Complete && CheckAttachProgress())
            {
                ProgressBarAttach(GetProgressFollowTarget(), GetDuration());
                PlaySound();
            }
        }

        // PORTED_RVA: 0x7cf320c
        private void PlaySound()
        {
            if (!string.IsNullOrEmpty(UnlockSound))
            {
                _processSound = Manager.SoundManager.PlaySound(UnlockSound);
            }
        }

        protected abstract bool CheckAttachProgress();
        protected abstract void OnStart();
        protected abstract double GetDuration();
        protected abstract IFollowTarget GetProgressFollowTarget();

        // PORTED_RVA: 0x7cf3260
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x7cf3264
        private void ProgressBarAttach(IFollowTarget target, double duration)
        {
            _progressBar = Manager.CacheManager.Take<LootChestProgressBarController>(CacheType.Object, "loot_progress_bar");
            _progressBar.Init(Manager.CacheManager, Manager.TsNow, BattleController.BattleUiController.MainCanvas, BattleController.BattleUiController.MainCamera);
            _progressBar.Show(target, duration, LootProgressBarScale, LootProgressBarOffset);
        }

        // PORTED_RVA: 0x7cf3398
        protected void ProgressBarDetach()
        {
            if (_progressBar != null && _progressBar.IsPlaing)
            {
                _progressBar.Dispose();
                _progressBar = null;
            }
        }

        // PORTED_RVA: 0x7cf3438
        protected override void OnDispose()
        {
            ProgressBarDetach();
            _processSound?.Stop(0.1f);
            base.OnDispose();
        }
    }
}
