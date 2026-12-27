// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.Expedition
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class Expedition : global::Assets.Core.Any.BaseCoreController
    {
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionsMercenariesPanelDescription _description;
        // PORTED_RVA: 0x51824d0
        // PORTED_RVA: 0x518256c
        public event global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlotHandler MercenaryInSlotChanged;

        // PORTED_RVA: 0x5182608
        public bool IsReadyToStart => CurrentMission != null && CurrentTransport != null;

        // PORTED_RVA: 0x5182628
        public bool IsCorrectSlots => !CheckSlots();

        // PORTED_RVA: 0x51827bc
        // PORTED_RVA: 0x51827c4
        public global::Models.Model.Battler.BattlerData.IBattlerMission CurrentMission { get; private set; }

        // PORTED_RVA: 0x51827cc
        // PORTED_RVA: 0x51827d4
        public global::Models.Model.Battler.Transport.Data.IBattlerTransport CurrentTransport { get; private set; }

        // PORTED_RVA: 0x51827dc
        // PORTED_RVA: 0x51827e4
        public global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryTransportDescription CurrentClientTransportDescription { get; private set; }

        // PORTED_RVA: 0x51827ec
        public global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlot> Slots { get; } = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlot>();

        // PORTED_RVA: 0x51827f4
        public Expedition() { }

        // PORTED_RVA: 0x518287c
        public Expedition(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Expeditions.ExpeditionsMercenariesPanelDescription description)
        {
            _manager = manager;
            _description = description;
        }

        // PORTED_RVA: 0x51828bc
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x51828c0
        public void SetCurrentMission(string missionId)
        {
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Models.Model.Battler.BattlerData.IBattlerMission> mission =
                _manager.Player.Context.SyncModels.UserEntities.UserEntity.BattlerModel.Get(missionId);
            if (mission.IsLeft)
            {
                return;
            }

            CurrentMission = mission.AsRight;
        }

        // PORTED_RVA: 0x5182be0
        public void SetCurrentTransport(string transportId)
        {
            Slots.Clear();
            global::Assets.Core.Models.NewMercenaries.Mercenaries newMercenaries = _manager.Player.NewMercenaries;
            global::Framework.Legacy.Core.Either.IEither<global::Framework.Legacy.Core.Value.IValue, global::Models.Model.Battler.Transport.Data.IBattlerTransport> transport =
                newMercenaries.Transports.Get(transportId);
            if (transport.IsLeft)
            {
                return;
            }

            newMercenaries.Transports.SelectCurrentTransport(transportId);
            CurrentTransport = transport.AsRight;
            CurrentClientTransportDescription = _manager.References.NewMercenariesDescription.Transports[transportId];
            foreach (global::Models.Model.Battler.Transport.Data.IBattlerTransportSlot slot in newMercenaries.Transports.GetSlots())
            {
                Slots.Add(new global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlot(
                    _manager,
                    CurrentClientTransportDescription.MercenariesSlots[slot.Id],
                    this,
                    slot));
            }

            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlot slot in Slots)
            {
                slot.UnsetSetMercenaryInSlot();
            }
        }

        // PORTED_RVA: 0x51832f0
        public void UnsetSetMercenaryInSlot(string mercenaryId)
        {
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlot slot in global::System.Linq.Enumerable.Where(Slots, slot => slot.IsMercenarySet && slot.CurrentMercenary.Id == mercenaryId))
            {
                slot.UnsetSetMercenaryInSlot();
                return;
            }
        }

        // PORTED_RVA: 0x5183654
        public global::System.Collections.Generic.List<string> GetCurrentMercenariesIdList()
        {
            var result = new global::System.Collections.Generic.List<string>();
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlot slot in Slots)
            {
                if (slot.IsMercenarySet)
                {
                    result.Add(slot.CurrentMercenary.Id);
                }
            }

            return result;
        }

        // PORTED_RVA: 0x51838d8
        public global::System.Collections.Generic.List<global::System.ValueTuple<string, float, bool>> GetAvailableMercenariesIdList()
        {
            global::Assets.Core.Models.NewMercenaries.Mercenaries newMercenaries = _manager.Player.NewMercenaries;
            global::System.Collections.Generic.List<string> currentIds = GetCurrentMercenariesIdList();
            var result = new global::System.Collections.Generic.List<global::System.ValueTuple<string, float, bool>>();
            foreach (global::Models.Model.Mercenaries.Mercenary.IMercenary mercenary in newMercenaries.ExistMercenaries)
            {
                float gs = (int)mercenary.Description.Gs.GetGearScore(mercenary.ExperienceResource.CurrentLevel);
                result.Add((mercenary.Id, gs, !currentIds.Contains(mercenary.Id)));
            }

            return result;
        }

        // PORTED_RVA: 0x5183f04
        private global::System.Collections.Generic.IEnumerable<global::Models.Model.Mercenaries.Mercenary.IMercenary> GetAvailableMercenariesList()
        {
            global::Assets.Core.Models.NewMercenaries.Mercenaries newMercenaries = _manager.Player.NewMercenaries;
            global::System.Collections.Generic.List<string> currentIds = GetCurrentMercenariesIdList();
            foreach (global::Models.Model.Mercenaries.Mercenary.IMercenary mercenary in newMercenaries.ExistMercenaries)
            {
                if (!currentIds.Contains(mercenary.Id))
                {
                    yield return mercenary;
                }
            }
        }

        // PORTED_RVA: 0x5183f78
        public global::Models.Model.Mercenaries.Mercenary.IMercenary GetMercenaryForSlot(global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlotController slot)
        {
            global::System.Collections.Generic.IEnumerable<global::Models.Model.Mercenaries.Mercenary.IMercenary> available = GetAvailableMercenariesList();
            if (!global::System.Linq.Enumerable.Any(available))
            {
                return null;
            }

            available = slot.Slot.Type == global::Models.Model.Battler.Transport.BattlerTransportSlot.BattlerTransportSlotType.Loader
                ? global::System.Linq.Enumerable.Where(available, mercenary => mercenary.Description.Fractions.Contains(CurrentMission.Description.LoaderSlotFaction))
                : global::System.Linq.Enumerable.Where(available, mercenary => slot.Slot.Description.Fractions.Count == 0 || global::System.Linq.Enumerable.Any(mercenary.Description.Fractions, fraction => slot.Slot.Description.Fractions.Contains(fraction)));

            global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription> mercenaries =
                _manager.References.NewMercenariesDescription.Mercenaries;
            available = global::System.Linq.Enumerable.Where(available, mercenary => slot.Slot.Description.Roles.Count == 0 || slot.Slot.Description.Roles.Contains(mercenaries[mercenary.Id].Role));
            return slot.Slot.Description.GetSortedMercenary(available);
        }

        // PORTED_RVA: 0x5182640
        private bool CheckSlots()
        {
            bool hasLoader = false;
            bool hasOther = false;
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenarySlot slot in Slots)
            {
                if (slot.Type == global::Models.Model.Battler.Transport.BattlerTransportSlot.BattlerTransportSlotType.Loader)
                {
                    hasLoader = slot.IsMercenarySet;
                }
                else if (!hasOther)
                {
                    hasOther = slot.IsMercenarySet;
                }
            }

            return hasOther & hasLoader;
        }

        // PORTED_RVA: 0x5184188
        public float GetRecommendedGs()
        {
            return CurrentMission != null ? CurrentMission.Description.RecommendedGearScore : 0f;
        }

        // PORTED_RVA: 0x51842ac
        public global::System.Collections.Generic.List<string> GetCurrentBuffs()
        {
            return global::Models.Model.Battler.Description.GearScoreCalculator.GetAdditionPackBuffs(
                global::System.Linq.Enumerable.ToList(
                    global::System.Linq.Enumerable.Select(
                        global::System.Linq.Enumerable.Where(Slots, slot => slot.IsMercenarySet),
                        slot => slot.CurrentMercenary)));
        }

        // PORTED_RVA: 0x51844c4
        public void OnMercenaryInSlotChanged()
        {
            MercenaryInSlotChanged?.Invoke();
        }

        // PORTED_RVA: 0x51844e0
        protected override void OnDeactivate()
        {
            MercenaryInSlotChanged = null;
            Slots.Clear();
        }
    }
}
