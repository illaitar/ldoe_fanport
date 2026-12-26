// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CocoonAttackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class CocoonAttackLocationActionView : LocationActionView<CocoonAttackLocationAction, CocoonAttackLocationActionViewDescription>
    {
        private static readonly int CocoonShotKey;

        // PORTED_RVA: 0x45f9aa8
        static CocoonAttackLocationActionView()
        {
            CocoonShotKey = Animator.StringToHash("CocoonShot");
        }

        // PORTED_RVA: 0x45f9900
        public CocoonAttackLocationActionView(GameManager manager, BattleController battleController, CocoonAttackLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x45f9970
        protected override void OnInit()
        {
            base.OnInit();
            BattleController.Characters[Action.CharacterModel].CharacterContainer.Animator.SetTrigger(CocoonShotKey);
        }

        // PORTED_RVA: 0x45f9aa4
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
