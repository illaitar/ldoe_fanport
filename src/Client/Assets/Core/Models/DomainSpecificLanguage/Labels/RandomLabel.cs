// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.RandomLabel
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class RandomLabel : ILabel
    {
        private readonly IList<(IAmount, ILabel)> _labels;
        private readonly string _random;

        // PORTED_RVA: 0x46718f8
        public RandomLabel(IDictionary<string, object> descrNode)
        {
            _random = descrNode.GetString("random");
            _labels = new List<(IAmount, ILabel)>();
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("labels"))
            {
                IAmount item = FactoryManager.Factory.Build<IAmount>(node.GetValue("weight", 1));
                ILabel item2 = FactoryManager.Factory.Build<ILabel>(node.GetValue("label", ""));
                _labels.Add((item, item2));
            }
        }

        // PORTED_RVA: 0x4671f3c
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            double num = CalcWeightsSum(entity, arguments);
            double probability = GetProbability(entity);
            double num2 = 0.0;
            for (int i = 0; i < _labels.Count; i++)
            {
                num2 += _labels[i].Item1.Generate(entity, arguments);
                if (i == _labels.Count - 1 || probability <= num2 / num)
                {
                    return _labels[i].Item2.GetLabel(entity, arguments);
                }
            }

            return "";
        }

        // PORTED_RVA: 0x46722d4
        private double CalcWeightsSum(IEntity entity, IArguments arguments)
        {
            return _labels.Sum(((IAmount, ILabel) weightAmount) => weightAmount.Item1.Generate(entity, arguments));
        }

        // PORTED_RVA: 0x46723d0
        private double GetProbability(IEntity entity)
        {
            if (string.IsNullOrEmpty(_random))
            {
                return Random.value;
            }

            return entity.Context.Player.RandomModels[_random].FromRange(0f, 1f);
        }
    }
}
