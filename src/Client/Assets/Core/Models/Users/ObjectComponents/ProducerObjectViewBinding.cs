// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.ProducerObjectViewBinding
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class ProducerObjectViewBinding
    {
        // PORTED_RVA: 0x5fb60a4
        public string Path { get; }

        // PORTED_RVA: 0x5fb60ac
        public ProducerObjectBindingKind Kind { get; }

        // PORTED_RVA: 0x5fb60b4
        public string Param { get; }

        // PORTED_RVA: 0x5fb60bc
        public HashSet<string> States { get; }

        // PORTED_RVA: 0x5fb60c4
        public ProducerObjectViewBinding(IDictionary<string, object> descrNode)
        {
            Path = descrNode.GetString("path", string.Empty);
            Kind = descrNode.GetEnum<ProducerObjectBindingKind>("kind").GetValueOrDefault();
            Param = descrNode.GetString("param", string.Empty);
            States = new HashSet<string>(descrNode.GetStringList("states"));
        }
    }
}
