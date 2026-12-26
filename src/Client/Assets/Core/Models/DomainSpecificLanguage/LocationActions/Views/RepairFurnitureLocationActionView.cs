// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.RepairFurnitureLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.LootObjects;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;
using Random = UnityEngine.Random;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class RepairFurnitureLocationActionView : LocationActionView<RepairFurnitureLocationAction, SimpleLocationActionViewDescription>
    {
        private CharacterController _character;
        private LootChestProgressBarController _progressBar;

        // PORTED_RVA: 0x46459e0
        public RepairFurnitureLocationActionView(GameManager manager, BattleController battleController, RepairFurnitureLocationAction action)
            : base(manager, battleController, action)
        {
            _character = battleController.Characters[Action.Character];
            _character.CharacterContainer.AnimatorController.UseContainer();
            _progressBar = Manager.CacheManager.Take<LootChestProgressBarController>(CacheType.Object, "loot_progress_bar");
            _progressBar.Init(Manager.CacheManager, Manager.TsNow, BattleController.BattleUiController.MainCanvas, BattleController.BattleUiController.Container.MainCamera);
            _progressBar.Show(new FollowTransformTarget(_character.CachedTransform, true), Action.Description.Duration, 1f, Vector3.up * 160f);
            StructureView structureView = Manager.References.FurnitureViews[Action.Building.Description.Id];
            if (structureView.RepairSound.Count > 0)
            {
                Manager.SoundManager.PlaySound(structureView.RepairSound[Random.Range(0, structureView.RepairSound.Count)]);
            }
        }

        // PORTED_RVA: 0x4645e88
        protected override void OnActionComplete(ILocationAction action)
        {
            _character.CharacterContainer.AnimatorController.StopActionStance();
            if (_progressBar != null && _progressBar.IsInited)
            {
                _progressBar.Dispose();
                _progressBar = null;
            }
        }
    }
}
