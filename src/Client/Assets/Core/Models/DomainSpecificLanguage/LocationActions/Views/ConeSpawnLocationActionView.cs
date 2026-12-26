// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ConeSpawnLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ConeSpawnLocationActionView : ConeAttackLocationActionView
    {
        // PORTED_RVA: 0x45fa47c
        public ConeSpawnLocationActionView(GameManager manager, BattleController battleController, IWeaponAttackLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x45fa480
        protected override void OnStart()
        {
            base.OnStart();
        }
    }
}
