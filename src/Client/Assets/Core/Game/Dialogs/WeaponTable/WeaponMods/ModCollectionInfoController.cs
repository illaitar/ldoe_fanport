// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.ModCollectionInfoController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.WeaponTable.WeaponMods.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.WeaponModules.View;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.WeaponTable.WeaponMods
{
    public class ModCollectionInfoController : ControllerBase
    {
        public ModCollectionInfoContainer Container;
        private string _modeId;
        private GameManager _manager;
        private WeaponModuleView _modeView;
        private BuildingCollection _collectionModel;

        // PORTED_RVA: 0x4dc0da8
        public void Init(GameManager manager, string modeId)
        {
            _manager = manager;
            _modeId = modeId;
            _modeView = _manager.References.WeaponModuleView[_modeId];
            WeaponModuleView view = manager.References.WeaponModuleView[modeId];
            _collectionModel = manager.Player.Collections.Get<BuildingCollection>(view.PlayerCollectionId);
            if (!string.IsNullOrEmpty(_modeView.VideoView) && _manager.Player.References.VideoViews.TryGetValue(_modeView.VideoView, out _))
            {
                Container.ContentModeStateGroup.State = 1;
            }
            else
            {
                Container.ContentModeStateGroup.State = 0;
                Container.Icon.sprite = _manager.LoadManager.GetSprite(_modeView.Icon);
                Container.Icon.SetNativeSize();
            }

            Container.NameLabel.text = LocalizationManager.GetTermTranslation(_modeView.Caption);
            DrawWeaponModStatsHelper.DrawStats(manager, view, Container.Parameters, Container.GoodColor, Container.BadColor);
            Container.DescriptionLabel.text = LocalizationManager.GetTermTranslation(_modeView.Description);
            Container.ModuleDescriptionLabel.text = LocalizationManager.GetTermTranslation(_modeView.ModuleDescription);
            _collectionModel.TryToCompleteFailed += OnCollectionTryToCompleteFailed;
            _collectionModel.Changed += OnCollectionChanged;
            UpdateFinalizeButton();
            Container.FinalizeButton.onClick.AddListener(OnFinalize);
            Container.AutoFillButton.onClick.AddListener(OnAutoFill);
            Container.AutoFillButton.interactable = BuilderCollectionFillerHelper.HasNeededStacks(_manager.Player, _collectionModel);
        }

        // PORTED_RVA: 0x4dc1eb8
        private void OnAutoFill()
        {
            BuilderCollectionFillerHelper.AutoFillCollection(_manager.Player, _collectionModel, _manager.ModelView.DialogsModel.OverlayDialogs);
            UpdateFinalizeButton();
        }

        // PORTED_RVA: 0x4dc1f08
        private void OnFinalize()
        {
            Arguments args = new Arguments();
            args.AddEntity("player", _manager.Player);
            args.AddEntity("location", _manager.LocationsManager.Current);
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            if (_collectionModel.CheckToComplete(_manager.Player))
            {
                _collectionModel.StartComplete(_manager.Player, args);
            }
        }

        // PORTED_RVA: 0x4dc2064
        private void OnCollectionChanged(IBuildingCollection collection)
        {
            UpdateFinalizeButton();
        }

        // PORTED_RVA: 0x4dc2068
        private void OnCollectionTryToCompleteFailed(IBuildingCollection collection)
        {
            Container.LabelNotifyController.Show(LocalizationManager.GetTermTranslation(_modeView.CompleteCollectionFailTerm));
        }

        // PORTED_RVA: 0x4dc1e00
        private void UpdateFinalizeButton()
        {
            bool canFinalize = !_collectionModel.IsCompleted && _collectionModel.IsBuilt;
            Container.ProgressPanel.SetSafeActive(!canFinalize && _modeView.HasPerk);
            Container.AutoFillButtonRoot.SetSafeActive(!canFinalize);
            Container.FinalizeButtonRoot.SetSafeActive(canFinalize);
        }

        // PORTED_RVA: 0x4dc2110
        public override void Dispose()
        {
            if (_collectionModel != null)
            {
                _collectionModel.Changed -= OnCollectionChanged;
                _collectionModel.TryToCompleteFailed -= OnCollectionTryToCompleteFailed;
            }

            Container.FinalizeButton.onClick.RemoveListener(OnFinalize);
            Container.AutoFillButton.onClick.RemoveListener(OnAutoFill);
        }

        // PORTED_RVA: 0x4dc22ac
        public ModCollectionInfoController()
        {
        }
    }
}
