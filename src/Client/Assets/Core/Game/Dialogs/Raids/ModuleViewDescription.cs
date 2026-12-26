// PORTED_CLASS: Assets.Core.Game.Dialogs.Raids.ModuleViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Raids
{
    public readonly struct ModuleViewDescription
    {
        // PORTED_RVA: 0x4ec8950
        public string Icon { get; }

        // PORTED_RVA: 0x4ec8958
        public string ColorId { get; }

        // PORTED_RVA: 0x4ec8960
        public ModuleViewDescription(IDictionary<string, object> descrNode)
        {
            Icon = descrNode.GetString("icon", string.Empty);
            ColorId = descrNode.GetString("color_id", string.Empty);
        }
    }
}
