// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PlayerStorageAmount
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PlayerStorageAmount : Amount
    {
        private readonly string[] _path;

        // PORTED_RVA: 0x47e108c
        public PlayerStorageAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _path = descrNode.GetString("path", string.Empty).Split('.');
        }

        // PORTED_RVA: 0x47e1134
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            if (_path.Length == 0)
            {
                return 0.0;
            }

            PlayerStorageModels storages = entity.Context.Player.PlayerStorages;
            if (!storages.HasModel(_path[0]))
            {
                return 0.0;
            }

            object current = storages.GetModel(_path[0]).PropertiesNode;
            for (int i = 1; i < _path.Length; i++)
            {
                IDictionary<string, object> node = current.AsNode();
                if (!node.TryGetValue(_path[i], out current))
                {
                    return 0.0;
                }
            }

            if (current != null && (current.GetType().IsValueType || current is string))
            {
                return Convert.ToDouble(current);
            }
            return 0.0;
        }
    }
}
