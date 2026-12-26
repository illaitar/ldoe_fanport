// PORTED_CLASS: LocalPackages.Producer.Runtime.ProducerObjectiveBinding
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace LocalPackages.Producer.Runtime
{
    public readonly struct ProducerObjectiveBinding
    {
        public readonly IProducerObjectives Objectives;
        public readonly IProducerObjective Objective;

        // PORTED_RVA: 0x5f07668
        public bool IsEmpty => Objectives == null;

        // PORTED_RVA: 0x5f07638
        public ProducerObjectiveBinding(IProducerObjectives objectives, IProducerObjective objective)
        {
            Objectives = objectives;
            Objective = objective;
        }

        // PORTED_RVA: 0x5f07678
        public ProducerObjectiveBinding With(IProducerObjective objective)
        {
            return new ProducerObjectiveBinding(Objectives, objective);
        }

        // PORTED_RVA: 0x5f076c0
        public override string ToString()
        {
            string id = Objective?.Id;
            if (id != null)
                return id;

            return Objectives != null ? "квест" : "—";
        }
    }
}
