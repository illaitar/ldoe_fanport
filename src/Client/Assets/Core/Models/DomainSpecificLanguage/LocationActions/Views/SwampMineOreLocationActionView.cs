// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.SwampMineOreLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Game.Battle.LootObjects;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class SwampMineOreLocationActionView : LocationActionView<SwampMineOreLocationAction, SwampMineOreLocationActionViewDescription>
    {
        private readonly SwampRigLyingObjectContainer _container;
        private LootChestProgressBarController _progressBar;
        private bool _miningStart;
        private ISoundUnit _sound;

        // PORTED_RVA: 0x4653b54
        public SwampMineOreLocationActionView(GameManager manager, BattleController battleController, SwampMineOreLocationAction action) : base(manager, battleController, action)
        {
            action.OnUpdate += OnUpdate;
            action.StartMining += OnStartMining;
            _container = (SwampRigLyingObjectContainer)battleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair(action.Target).Value.Container;
        }

        // PORTED_RVA: 0x4653dc8
        private void OnUpdate(double delta)
        {
            if (_miningStart)
            {
                _container.SetMineProgress(Action.MineProgress);
            }
        }

        // PORTED_RVA: 0x4653e00
        private void OnStartMining()
        {
            _container.StartMiningAnimation();
            _miningStart = true;
            ProgressBarAttach(Action.Duration);
            _sound = Manager.SoundManager.PlaySound(ViewDescription.Sound);
        }

        // PORTED_RVA: 0x4653ea0
        private void ProgressBarAttach(double duration)
        {
            _progressBar = Manager.CacheManager.Take<LootChestProgressBarController>(CacheType.Object, "loot_progress_bar");
            _progressBar.Init(Manager.CacheManager, Manager.TsNow, BattleController.BattleUiController.MainCanvas, BattleController.BattleUiController.Container.MainCamera);
            _progressBar.Show(new FollowTransformTarget(_container.RootTransform, true), duration, 1f, Vector3.up * 160f);
        }

        // PORTED_RVA: 0x4654054
        protected void ProgressBarDetach()
        {
            if (_progressBar != null && _progressBar.IsPlaing)
            {
                _progressBar.Dispose();
                _progressBar = null;
            }
        }

        // PORTED_RVA: 0x46540f4
        protected override void OnActionComplete(ILocationAction action)
        {
            _container.StopMiningAnimation();
            ProgressBarDetach();
        }

        // PORTED_RVA: 0x465411c
        protected override void OnDispose()
        {
            base.OnDispose();
            Action.OnUpdate -= OnUpdate;
            Action.StartMining -= OnStartMining;
            ProgressBarDetach();
            _sound?.Stop();
        }
    }
}
