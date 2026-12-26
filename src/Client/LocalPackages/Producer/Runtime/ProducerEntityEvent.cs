// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerEntityEvent
using Assets.Core.Models.Users.LocationObject;

namespace LocalPackages.Producer.Runtime
{
    public readonly struct ProducerEntityEvent
    {
        // PORTED_RVA: 0x5d8e90c
        public ProducerEntityEventKind Kind { get; }

        // PORTED_RVA: 0x5d8e914
        public SpawnedEntity Spawn { get; }

        // PORTED_RVA: 0x5d8e91c
        public LocationObjectModel Model { get; }

        // PORTED_RVA: 0x5d8e924
        public string EntityId { get; }

        // PORTED_RVA: 0x5d8e92c
        public int Amount { get; }

        // PORTED_RVA: 0x5d8e934
        public ProducerEntityEvent(
            ProducerEntityEventKind kind,
            SpawnedEntity spawn,
            LocationObjectModel model,
            string entityId,
            int amount)
        {
            Kind = kind;
            Spawn = spawn;
            Model = model;
            EntityId = entityId;
            Amount = amount;
        }
    }
}
