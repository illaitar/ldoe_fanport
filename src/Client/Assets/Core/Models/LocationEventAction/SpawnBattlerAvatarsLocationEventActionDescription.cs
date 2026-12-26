// PORTED_CLASS: Assets.Core.Models.LocationEventAction.SpawnBattlerAvatarsLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.NewMercenaries;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.Transport.Data;
using Models.Model.Mercenaries.Mercenary;
using UnityEngine;

namespace Assets.Core.Models.LocationEventAction
{
    public class SpawnBattlerAvatarsLocationEventActionDescription : LocationEventActionDescription
    {
        // PORTED_RVA: 0x5ce3f88
        public SpawnBattlerAvatarsLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5ce3f8c
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            Mercenaries newMercenaries = player.Context.Player.NewMercenaries;
            IEither<IValue, IBattlerTransport> current = newMercenaries.Transports.GetCurrent();
            NewMercenariesDescription newMercenariesDescription = player.Context.References.NewMercenariesDescription;
            if (!current.IsRight)
            {
                return;
            }
            if (!newMercenariesDescription.Transports.TryGetValue(current.AsRight.Id, out NewMercenaryTransportDescription transportDescription))
            {
                return;
            }
            foreach (IBattlerTransportSlot slot in current.AsRight)
            {
                if (!slot.IsEmpty)
                {
                    IEither<IValue, IMercenary> mercenary = newMercenaries.GetMercenary(slot.MercenaryId);
                    if (transportDescription.AvatarSlots.TryGetValue(slot.Id, out BattlerTransportAvatarSpawnDescription spawnDescription)
                        && newMercenariesDescription.Mercenaries.TryGetValue(slot.MercenaryId, out NewMercenaryDescription mercenaryDescription)
                        && !mercenary.IsLeft)
                    {
                        int num = (int)spawnDescription.Amount.Generate(location);
                        for (int i = 0; i < num; i++)
                        {
                            SpawnAvatar(player, location, arguments, spawnDescription, mercenaryDescription.AvatarId);
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x5ce4898
        private void SpawnAvatar(IEntity player, IEntity location, IArguments arguments, BattlerTransportAvatarSpawnDescription spawnDescription, string avatarId)
        {
            global::Assets.Core.Models.Characters.Characters characters = location.Get<global::Assets.Core.Models.Characters.Characters>("characters");
            Vector3 position = spawnDescription.Position.Generate(player, location);
            CharacterModel characterModel = characters.AddAvatar(avatarId, position, location, player, spawnDescription.Rotation);
            LocationModel locationModel = (LocationModel)location;
            foreach (string party in spawnDescription.Parties)
            {
                locationModel.AddToParty(party, characterModel);
            }
            characterModel.SetTriggerAssociations(spawnDescription.TriggersAssociation);
            spawnDescription.Reward.Award(characterModel, arguments);
            if (!string.IsNullOrEmpty(spawnDescription.Behaviour))
            {
                characterModel.SetBehaviour(spawnDescription.Behaviour);
            }
            characterModel.States.Activate("has_target");
            characterModel.States.Activate("auto");
            if (!string.IsNullOrEmpty(spawnDescription.LocationObjectId))
            {
                characterModel.SetLocationObjectId(spawnDescription.LocationObjectId);
            }
            characterModel.InitPosition();
        }
    }
}
