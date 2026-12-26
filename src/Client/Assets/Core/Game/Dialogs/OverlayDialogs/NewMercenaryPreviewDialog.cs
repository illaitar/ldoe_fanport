// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.NewMercenaryPreviewDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Globalization;
using Assets.Core.Any;
using Assets.Core.Any.Tween;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Dialogs.Barracks;
using Assets.Core.Game.Dialogs.Expeditions;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using Assets.Core.Game.UI.State;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using I2.Loc;
using Models.Model.Battler.Description;
using Models.Model.Mercenaries.Mercenary;
using Models.Model.Mercenaries.Mercenary.Description;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class NewMercenaryPreviewDialog : ModalDialogController
    {
        [SerializeField]
        private NewMercenaryPreviewDialogContainer _container;
        private BarracksMercenaryViewModel _barracksMercenaryViewModel;
        private IdentifiedInstanceCache<MercenariesViewDataCacheKey, MercenariesViewDataCacheValue> _mercenaryCache;
        private MercenaryPoseViewController _mercenaryPoseViewController;
        private NewMercenaryDescription _newMercenaryDescription;

        // PORTED_RVA: 0x4f12d40
        protected override void OnInit()
        {
            base.OnInit();
            _barracksMercenaryViewModel = new BarracksMercenaryViewModel(_manager);
            _mercenaryCache = MercenaryViewHelper.GetCache();
            _mercenaryPoseViewController = new MercenaryPoseViewController(_manager, _container.CharacterPlacer, _mercenaryCache);
            _mercenaryPoseViewController.Activate();
            _container.MercenaryShortStatController.Init(_manager);
            _container.MercenaryFractionController.Init(_manager);
            _container.MercenaryRoleController.Init(_manager);
            _container.MercenaryFullStatController.Init(_manager);
            foreach (NewMercenaryPerkController perk in _container.Perks)
            {
                perk.Init(_manager, OnPerkButtonClickHandler);
            }

            _container.TabState.StateChanged += OnStateChanged;
        }

        // PORTED_RVA: 0x4f1308c
        private void OnPerkButtonClickHandler()
        {
            if (_container.TabState.State == 2)
            {
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
            }

            _container.TabState.State = 2;
        }

        // PORTED_RVA: 0x4f1312c
        protected override void OnShow()
        {
            base.OnShow();
            CachedTransform.SetAsLastSibling();
            _container.CharacterPlacer.gameObject.SetSafeActive(true);
            UpdateView();
        }

        // PORTED_RVA: 0x4f13188
        private void UpdateView()
        {
            _container.TabState.State = 0;
            IEither<IValue, IMercenary> mercenary = _manager.Player.NewMercenaries.GetMercenary(_newMercenaryDescription.Id);
            _container.MercenaryName.text = LocalizationManager.GetTermTranslation(_newMercenaryDescription.Name, true, 0, true, false, null, null, true);
            UpdateStats();
            UpdatePoseView(_newMercenaryDescription);
            UpdateFractionsView(_newMercenaryDescription);
            UpdateRolesView(_newMercenaryDescription);
            UpdateMercenaryPerks(_newMercenaryDescription);
            UpdateGearScore(mercenary);
            UpdateEvolves(mercenary);
        }

        // PORTED_RVA: 0x4f132e0
        private void UpdateStats()
        {
            _container.MercenaryFullStatController.Clear();
            _container.MercenaryShortStatController.Clear();
            _container.MercenaryFullStatController.UpdateView(_newMercenaryDescription);
            _container.MercenaryShortStatController.ShowMercenaryStats(_newMercenaryDescription);
        }

        // PORTED_RVA: 0x4f136e4
        private void UpdateMercenaryPerks(NewMercenaryDescription mercenaryDescription)
        {
            foreach (NewMercenaryPerkController perk in _container.Perks)
            {
                perk.Clear();
            }

            for (int i = 0; i < mercenaryDescription.Perks.Count && i < _container.Perks.Count; i++)
            {
                _container.Perks[i].Setup(mercenaryDescription.Perks[i]);
            }
        }

        // PORTED_RVA: 0x4f134a4
        private void UpdateFractionsView(NewMercenaryDescription mercenaryDescription)
        {
            _container.MercenaryFractionController.Clear();
            var fractions = _manager.References.NewMercenariesDescription.Fractions;
            NewMercenaryDescription desc = _manager.References.NewMercenariesDescription.Mercenaries.Get<NewMercenaryDescription>(mercenaryDescription.Id);
            for (int i = 0; i < desc.Fractions.Length; i++)
            {
                NewMercenaryFractionDescription fractionDescription = fractions.Get<NewMercenaryFractionDescription>(desc.Fractions[i]);
                _container.MercenaryFractionController.SetFraction(fractionDescription);
            }
        }

        // PORTED_RVA: 0x4f135ec
        private void UpdateRolesView(NewMercenaryDescription mercenaryDescription)
        {
            _container.MercenaryRoleController.Clear();
            var roles = _manager.References.NewMercenariesDescription.Roles;
            NewMercenaryDescription desc = _manager.References.NewMercenariesDescription.Mercenaries.Get<NewMercenaryDescription>(mercenaryDescription.Id);
            NewMercenaryRoleDescription roleDescription = roles.Get<NewMercenaryRoleDescription>(desc.Role);
            _container.MercenaryRoleController.SetRole(roleDescription);
        }

        // PORTED_RVA: 0x4f13b7c
        private void UpdateEvolves(IEither<IValue, IMercenary> mercenary)
        {
            _container.MercenaryGearScoreController.UpdateEvolveWithMercenary(mercenary.IsRight ? mercenary.AsRight : null, _manager.Player.NewMercenaries);
        }

        // PORTED_RVA: 0x4f13900
        private void UpdateGearScore(IEither<IValue, IMercenary> mercenary)
        {
            if (mercenary.IsRight)
            {
                _container.MercenaryGearScoreController.UpdateGearScoreWithMercenary(mercenary.AsRight);
                return;
            }

            if (global::Models.Model.Mercenaries.Mercenary.Description.MercenaryDescription.Enum.TryFromId(_newMercenaryDescription.Id, out global::Models.Model.Mercenaries.Mercenary.Description.MercenaryDescription desc))
            {
                float gearScore = desc.Gs.GetGearScore(0);
                _container.MercenaryGearScoreController.UpdateGearScoreWithValue(gearScore.ToString(CultureInfo.InvariantCulture));
            }
        }

        // PORTED_RVA: 0x4f13ce8
        protected override void OnHide()
        {
            NotCache = DialogAnimation == null;
            _container.ModelRenderer.InterruptRender();
            _container.CharacterPlacer.gameObject.SetSafeActive(false);
            base.OnHide();
        }

        // PORTED_RVA: 0x4f13d9c
        public void Setup(string mercenaryId)
        {
            _newMercenaryDescription = _manager.References.NewMercenariesDescription.Mercenaries.Get<NewMercenaryDescription>(mercenaryId);
        }

        // PORTED_RVA: 0x4f13358
        private void UpdatePoseView(NewMercenaryDescription mercenaryDescription)
        {
            _mercenaryPoseViewController.Release();
            _mercenaryPoseViewController.PlaceCharacter(mercenaryDescription.Previews[0]);
            _container.CharacterPlacer.gameObject.SetLayerRecursive(LayerMask.NameToLayer("UIRenderTexture"));
            _container.ModelRenderer.StartRender(false, _manager.RenderTexturePool);
        }

        // PORTED_RVA: 0x4f13e20
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f13e28
        private void OnStateChanged(int state)
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            Vector3 localPosition = _container.Scroll.content.localPosition;
            _container.Scroll.content.localPosition = new Vector3(localPosition.x, _container.Scroll.viewport.GetHeight() * 0.5f, localPosition.z);
            if (_container.Animations.Count <= state)
            {
                return;
            }

            _container.Animations[state].StopAndReset();
            _container.Animations[state].Play(false, null);
        }

        // PORTED_RVA: 0x4f13f9c
        protected override void OnDispose()
        {
            base.OnDispose();
            _container.TabState.StateChanged -= OnStateChanged;
            _container.ModelRenderer.InterruptRender();
            _mercenaryPoseViewController.Deactivate();
            _mercenaryCache.Dispose();
            _container.MercenaryShortStatController.Dispose();
            _container.MercenaryFractionController.Dispose();
            _container.MercenaryRoleController.Dispose();
            _container.MercenaryFullStatController.Dispose();
            foreach (NewMercenaryPerkController perk in _container.Perks)
            {
                perk.Dispose();
            }
        }

        // PORTED_RVA: 0x4f141f4
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f14288
        public NewMercenaryPreviewDialog()
        {
        }
    }
}
