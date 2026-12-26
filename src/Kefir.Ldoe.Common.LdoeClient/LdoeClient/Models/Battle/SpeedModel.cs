// PORTED_CLASS: LdoeClient.Models.Battle.SpeedModel
using Framework.Legacy.Ecs.Entity;
using Models.Model.CharacterDescription;

namespace LdoeClient.Models.Battle
{
    public class SpeedModel : ISpeedModel
    {
        private readonly IEntity _entity;
        private readonly ICharacterDescription _characterDescription;

        // PORTED_RVA: 0x8a16e88
        public float BaseSpeed => _characterDescription.Speed;

        // PORTED_RVA: 0x8a16f2c
        public float CurrentSpeed => _characterDescription.GetSpeed(_entity);

        // PORTED_RVA: 0x8a16e44
        public SpeedModel(IEntity entity, ICharacterDescription characterDescription)
        {
            _entity = entity;
            _characterDescription = characterDescription;
        }
    }
}
