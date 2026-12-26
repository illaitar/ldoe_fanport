// PORTED_CLASS: Assets.Core.Models.Location.Spawners.SpawnerPoolRowDescription
namespace Assets.Core.Models.Location.Spawners
{
    public readonly struct SpawnerPoolRowDescription
    {
        // PORTED_RVA: 0x5d1c394
        public LocationCharacterDescription Character { get; }
        // PORTED_RVA: 0x5d1c39c
        public int SimpleAmount { get; }
        // PORTED_RVA: 0x5d1c3a4
        public bool HasSimpleAmount { get; }

        // PORTED_RVA: 0x5d19d84
        public string AvatarId => Character.Id;

        // PORTED_RVA: 0x5d1c08c
        public SpawnerPoolRowDescription(LocationCharacterDescription character, int simpleAmount)
        {
            Character = character;
            SimpleAmount = simpleAmount;
            HasSimpleAmount = true;
        }

        // PORTED_RVA: 0x5d1c06c
        public SpawnerPoolRowDescription(LocationCharacterDescription character)
        {
            Character = character;
            SimpleAmount = 0;
            HasSimpleAmount = false;
        }
    }
}
