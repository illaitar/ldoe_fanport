// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.MercenarySlotController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Barracks;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.NewMercenaries.Battler;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.Transport.BattlerTransportSlot;
using Models.Model.Mercenaries;
using Models.Model.Mercenaries.Mercenary;
using UnityEngine;

using Extensions;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class MercenarySlotController : ControllerBase
    {
        [SerializeField]
        private MercenarySlotContainer _container;
        private GameManager _manager;
        private Expedition _currentExpedition;
        private MercenaryPoseViewController _mercenaryPoseViewController;

        // PORTED_RVA: 0x5196318
        // PORTED_RVA: 0x5196320
        public MercenarySlot Slot { get; private set; }

        // PORTED_RVA: 0x519129c
        public void Init(
            GameManager manager,
            Expedition currentExpedition,
            MercenarySlot slot,
            string label,
            IdentifiedInstanceCache<MercenariesViewDataCacheKey, MercenariesViewDataCacheValue> identifiedInstanceCache)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _currentExpedition = currentExpedition;
            Slot = slot;
            _mercenaryPoseViewController = new MercenaryPoseViewController(_manager, _container.CharacterPlacer, identifiedInstanceCache);
            _mercenaryPoseViewController.Activate();
            _container.FractionController.Init(_manager);
            _container.SetState(0);
            _container.SetLabel(label);
            _container.Button.onClick.AddListener(OpenMercenariesDialog);
            DrawLoaderFraction();
            DrawSlotObject();
        }

        // PORTED_RVA: 0x51965c4
        private void DrawSlotObject()
        {
            if (_currentExpedition.CurrentMission == null)
            {
                return;
            }

            string missionId = _currentExpedition.CurrentMission.Id;
            BattlerMissionDescription missionDesc = _manager.References.BattlerMissions[missionId];
            if (!missionDesc.ObjectToSlot.TryGetValue(Slot.Description.Id, out string objectId) || string.IsNullOrEmpty(objectId))
            {
                return;
            }

            IItemTooltipDescription objectDesc = _manager.References.NewMercenariesDescription.ExpeditionObjectsDescriptions[objectId];
            _container.InitObjectDrawer(_manager, objectDesc);
        }

        // PORTED_RVA: 0x5196328
        private void DrawLoaderFraction()
        {
            if (Slot.Type != BattlerTransportSlotType.Loader)
            {
                return;
            }

            if (_currentExpedition.CurrentMission == null)
            {
                return;
            }

            string fractionName = Enum.GetName(typeof(Fraction), _currentExpedition.CurrentMission.Description.LoaderSlotFaction)?.ToLower();
            if (string.IsNullOrEmpty(fractionName))
            {
                return;
            }

            if (!_manager.References.NewMercenariesDescription.Fractions.TryGetValue(fractionName, out NewMercenaryFractionDescription fractionDesc))
            {
                return;
            }

            _container.SetLoaderFraction(_manager.LoadManager.GetSprite(fractionDesc.Icon));
        }

        // PORTED_RVA: 0x519683c
        private void OpenMercenariesDialog()
        {
            MercenariesRentalDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<MercenariesRentalDialog>("mercenaries_rental_dialog");
            dialog.Setup(GetSortedMercenariesDescriptions(), _currentExpedition, Slot.Type, SetCurrentMercenary);
            dialog.Show();
        }

        // PORTED_RVA: 0x5196964
        private List<NewMercenaryDescription> GetSortedMercenariesDescriptions()
        {
            List<NewMercenaryDescription> result = new List<NewMercenaryDescription>();
            List<(string, float, bool)> availableMercenaries = _currentExpedition.GetAvailableMercenariesIdList();

            if (Slot.Type == BattlerTransportSlotType.Loader)
            {
                Fraction loaderFaction = _currentExpedition.CurrentMission.Description.LoaderSlotFaction;
                List<(NewMercenaryDescription description, float gs)> factionAvailable = new List<(NewMercenaryDescription, float)>();
                List<(NewMercenaryDescription description, float gs)> factionInTeam = new List<(NewMercenaryDescription, float)>();
                List<(NewMercenaryDescription description, float gs)> otherFaction = new List<(NewMercenaryDescription, float)>();

                foreach ((string id, float gs, bool isAvailable) in availableMercenaries)
                {
                    HashSet<Fraction> fractions = new HashSet<Fraction>();
                    IEither<IValue, IMercenary> mercEither = _manager.Player.NewMercenaries.GetMercenary(id);
                    if (mercEither.IsRight)
                    {
                        fractions.UnionWith(mercEither.AsRight.Description.Fractions);
                    }

                    NewMercenaryDescription desc = _manager.References.NewMercenariesDescription.Mercenaries[id];
                    if (fractions.Contains(loaderFaction))
                    {
                        if (isAvailable)
                        {
                            factionAvailable.Add((desc, gs));
                        }
                        else
                        {
                            factionInTeam.Add((desc, gs));
                        }
                    }
                    else
                    {
                        otherFaction.Add((desc, gs));
                    }
                }

                factionAvailable.Sort((left, right) => right.gs.CompareTo(left.gs));
                factionInTeam.Sort((left, right) => right.gs.CompareTo(left.gs));
                otherFaction.Sort((left, right) => right.gs.CompareTo(left.gs));

                result.AddRange(factionInTeam.Select(x => x.description).ToList());
                result.AddRange(factionAvailable.Select(x => x.description));
                result.AddRange(otherFaction.Select(x => x.description));
                return result;
            }

            List<(NewMercenaryDescription description, float gs)> availableList = new List<(NewMercenaryDescription, float)>();
            List<(NewMercenaryDescription description, float gs)> inTeamList = new List<(NewMercenaryDescription, float)>();

            foreach ((string id, float gs, bool isAvailable) in availableMercenaries)
            {
                NewMercenaryDescription desc = _manager.References.NewMercenariesDescription.Mercenaries[id];
                if (isAvailable)
                {
                    availableList.Add((desc, gs));
                }
                else
                {
                    inTeamList.Add((desc, gs));
                }
            }

            availableList.Sort((left, right) => right.gs.CompareTo(left.gs));
            inTeamList.Sort((left, right) => right.gs.CompareTo(left.gs));

            result.AddRange(availableList.Select(x => x.description));
            result.AddRange(inTeamList.Select(x => x.description));
            return result;
        }

        // PORTED_RVA: 0x5192fa8
        public void SetCurrentMercenary(string mercenaryId)
        {
            Slot.SetMercenaryInSlot(mercenaryId);
        }

        // PORTED_RVA: 0x5191fc4
        public void UpdateMercenaryView()
        {
            if (!InitedController)
            {
                return;
            }

            if (!Slot.IsMercenarySet)
            {
                _container.ModelRenderer.InterruptRender();
                _mercenaryPoseViewController.Release();
                _container.SetState(0);
                return;
            }

            NewMercenaryDescription currentMercenary = _manager.References.NewMercenariesDescription.Mercenaries[Slot.CurrentMercenary.Id];
            UpdateMercenaryView(currentMercenary);
        }

        // PORTED_RVA: 0x5197ba8
        private void UpdateMercenaryView(NewMercenaryDescription currentMercenary)
        {
            _container.SetState(1);
            _container.SetRarityState(currentMercenary.Rarity);
            _container.SetMercenaryName(currentMercenary.Name);
            SetFractionsView(currentMercenary);
            IEither<IValue, IMercenary> mercenary = _manager.Player.NewMercenaries.GetMercenary(currentMercenary.Id);
            _mercenaryPoseViewController.PlaceCharacter(mercenary, currentMercenary);
            _container.CharacterPlacer.gameObject.SetLayerRecursive(LayerMask.NameToLayer("UIRenderTexture"));
            _container.ModelRenderer.StartRender(true, _manager.RenderTexturePool);
        }

        // PORTED_RVA: 0x5197d00
        private void SetFractionsView(NewMercenaryDescription mercenaryDescription)
        {
            _container.FractionController.Clear();
            string[] fractions = _manager.References.NewMercenariesDescription.Mercenaries.Get<NewMercenaryDescription>(mercenaryDescription.Id).Fractions;
            for (int i = 0; i < fractions.Length; i++)
            {
                NewMercenaryFractionDescription fractionDesc = _manager.References.NewMercenariesDescription.Fractions.Get<NewMercenaryFractionDescription>(fractions[i]);
                _container.FractionController.SetFraction(fractionDesc);
            }
        }

        // PORTED_RVA: 0x5197e48
        private void OnEnable()
        {
            if (!InitedController || !Slot.IsMercenarySet)
            {
                return;
            }

            _container.ModelRenderer.StartRender(true, _manager.RenderTexturePool);
        }

        // PORTED_RVA: 0x5197e9c
        private void OnDisable()
        {
            if (!InitedController)
            {
                return;
            }

            _container.ModelRenderer.InterruptRender();
        }

        // PORTED_RVA: 0x5197ed0
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            _container.ModelRenderer.InterruptRender();
            CallDisposed();
            _container.Button.onClick.RemoveListener(OpenMercenariesDialog);
            _container.DisposeObjectDrawer();
            _container.FractionController.Dispose();
            _mercenaryPoseViewController.Deactivate();
        }

        // PORTED_RVA: 0x5197fd4
        public MercenarySlotController()
        {
        }
    }
}
