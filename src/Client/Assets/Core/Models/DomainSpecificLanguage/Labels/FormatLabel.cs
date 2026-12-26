// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.FormatLabel
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class FormatLabel : ILabel
    {
        private readonly ILabel _label;
        private readonly List<ILabel> _params;

        // PORTED_RVA: 0x4670958
        public FormatLabel(IDictionary<string, object> descrNode)
        {
            _label = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("label"));
            _params = new List<ILabel>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("params"))
            {
                _params.Add(FactoryManager.Factory.Build<ILabel>(node.GetString("type"), node));
            }
        }

        // PORTED_RVA: 0x4670f2c
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            string format = _label.GetLabel(entity, arguments);
            if (string.IsNullOrEmpty(format))
            {
                return string.Empty;
            }

            object[] array = new object[_params.Count];
            for (int i = 0; i < _params.Count; i++)
            {
                array[i] = _params[i].GetLabel(entity, arguments);
            }

            return string.Format(format, array);
        }
    }
}
