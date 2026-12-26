// PORTED_CLASS: Assets.Core.Ecs.System.BaitSystem
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.LocationSpawnPosition;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Ecs.System
{
    public class BaitSystem : RateSystem<LocationObjectModel>
    {
        private readonly BattleContext _context;
        private readonly EdgeLocationSpawnPosition _spawnPosition;

        // PORTED_RVA: 0x5b62c94
        public BaitSystem(BattleContext context)
            : base("bait", 1f)
        {
            _context = context;
            _spawnPosition = new EdgeLocationSpawnPosition(new Descriptions<object>
            {
                { "border", -2 }
            });
        }

        // PORTED_RVA: 0x5b62e04
        protected override void Update(LocationObjectModel item, double deltaTime)
        {
            BaitObject value = item.GetProperty<NonSerializableProperty<BaitObject>>("bait_avatars").Value;
            BaitObjectComponentDescription baitObjectComponentDescription = item.Description.Components.Get<BaitObjectComponentDescription>("bait");
            if (!item.Description.Components.Get<ITriggerComponentDescription>(baitObjectComponentDescription.ActivatedTriggerComponentId).CheckTrigger(_context.LocationModel, item))
            {
                return;
            }
            sbyte amount = baitObjectComponentDescription.GetAmount(_context.LocationModel, item);
            if (amount % value.Rate == 0)
            {
                Spawn((LyingObjectModel)item, value, baitObjectComponentDescription.PointName, value.Amount / value.Rate - amount / value.Rate);
            }
            sbyte b = (sbyte)(amount - 1);
            baitObjectComponentDescription.SetAmount(_context.LocationModel, item, b);
            if (b <= 0)
            {
                Remove(item);
            }
        }

        // PORTED_RVA: 0x5b630cc
        private void Spawn(LyingObjectModel item, BaitObject baitObject, string pointName, int index)
        {
            if (GetAvatar(baitObject, index, out BaitAvatar baitAvatar))
            {
                Characters characters = _context.LocationModel.Get<Characters>("characters");
                Vector3 position = _spawnPosition.Generate(_context.Player, _context.LocationModel);
                CharacterModel characterModel = characters.AddAvatar(baitAvatar.AvatarId, position, _context.LocationModel, _context.Player);
                characterModel.SetPointOfInterest(pointName, item.Position);
                if (!string.IsNullOrEmpty(baitAvatar.Behaviour))
                {
                    characterModel.SetBehaviour(baitAvatar.Behaviour);
                }
                characterModel.InitPosition();
            }
        }

        // PORTED_RVA: 0x5b63248
        public bool GetAvatar(BaitObject baitObject, int index, out BaitAvatar baitAvatar)
        {
            int num = 0;
            foreach ((BaitAvatar, int) baitAvatar2 in baitObject.BaitAvatars)
            {
                num += baitAvatar2.Item2;
                if (index < num)
                {
                    baitAvatar = baitAvatar2.Item1;
                    return true;
                }
            }
            baitAvatar = default(BaitAvatar);
            return false;
        }
    }
}
