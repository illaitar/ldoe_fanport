// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.GraphicsDeviceNameRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public sealed class GraphicsDeviceNameRequirement : Requirement
    {
        private readonly string _name;

        // PORTED_RVA: 0x4761c24
        public GraphicsDeviceNameRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _name = descrNode.GetString("name", "");
        }

        // PORTED_RVA: 0x4761cd8
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return SystemInfo.graphicsDeviceName.ToLower().IndexOf(_name, StringComparison.Ordinal) >= 0;
        }
    }
}
