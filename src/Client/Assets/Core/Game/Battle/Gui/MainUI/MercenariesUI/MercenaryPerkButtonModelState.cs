// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.MercenaryPerkButtonModelState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class MercenaryPerkButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x4cf9a64
        public MercenaryPerkButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x4cf9a6c
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return true;
        }
    }
}
