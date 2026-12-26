// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerHandle
using System;

namespace LocalPackages.Producer.Runtime
{
    public readonly struct ProducerHandle : IEquatable<ProducerHandle>
    {
        public readonly long Id;

        // PORTED_RVA: 0x5d9cd8c
        public bool IsValid => Id != 0;

        // PORTED_RVA: 0x5d9cd84
        public ProducerHandle(long id)
        {
            Id = id;
        }

        // PORTED_RVA: 0x5d9cd9c
        public bool Equals(ProducerHandle other)
        {
            return Id == other.Id;
        }

        // PORTED_RVA: 0x5d9cdac
        public override bool Equals(object obj)
        {
            return obj is ProducerHandle other && Id == other.Id;
        }

        // PORTED_RVA: 0x5d9ce24
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }

        // PORTED_RVA: 0x5d9ce2c
        public static bool operator ==(ProducerHandle a, ProducerHandle b)
        {
            return a.Id == b.Id;
        }

        // PORTED_RVA: 0x5d9ce38
        public static bool operator !=(ProducerHandle a, ProducerHandle b)
        {
            return a.Id != b.Id;
        }

        // PORTED_RVA: 0x5d9ce44
        public override string ToString()
        {
            return Id == 0 ? "Producer#invalid" : string.Format("Producer#{0}", Id);
        }
    }
}
