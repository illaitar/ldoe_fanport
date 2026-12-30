// PORTED_CLASS: Assets.Core.Ecs.System.AiSystem
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Ecs.System
{
    public class AiSystem : RateSystem<CharacterModel>
    {
        private readonly Player _player;
        private readonly LocationModel _location;
        private readonly Dictionary<CharacterModel, BattleContext> _battleContexts;

        // PORTED_RVA: 0x5b628c4
        public AiSystem(Player player, LocationModel location, Dictionary<CharacterModel, BattleContext> contexts)
            : base("ai", 30f, 3)
        {
            _battleContexts = contexts;
            _player = player;
            _location = location;
            Add(player.Character);
        }

        // PORTED_RVA: 0x5b629a4
        protected override void Update(CharacterModel item, double deltaTime)
        {
            if (global::Assets.Core.Game.Battle.ArcDrones.NativeDroneCoordinator.HandlesAi(item))
            {
                return;
            }
            if (_player.IsAlive() || item.Behaviour.RunOnPlayerDeath)
            {
                item.Behaviour.Update(deltaTime, _player, _location, item, _battleContexts[item]);
            }
        }

        // PORTED_RVA: 0x5b62b44
        protected override void OnItemAdded(CharacterModel characterModel)
        {
            base.OnItemAdded(characterModel);
            characterModel.Behaviour.GetDescription().PrepareOwner(characterModel);
        }
    }
}
