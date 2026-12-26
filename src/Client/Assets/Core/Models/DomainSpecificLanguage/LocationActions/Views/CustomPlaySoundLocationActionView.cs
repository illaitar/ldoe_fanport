// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CustomPlaySoundLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class CustomPlaySoundLocationActionView : LocationActionView<CustomPlaySoundLocationAction, CustomPlaySoundLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45fb8f4
        public CustomPlaySoundLocationActionView(GameManager manager, BattleController battleController, CustomPlaySoundLocationAction action)
            : base(manager, battleController, action)
        {
            Action.OnComplete += OnActionComplete;
        }

        // PORTED_RVA: 0x45fb9c8
        protected override void OnDispose()
        {
            Action.OnComplete -= OnActionComplete;
        }

        // PORTED_RVA: 0x45fba54
        protected override void OnActionComplete(ILocationAction action)
        {
            if (!ViewDescription.Is3d)
            {
                Manager.SoundManager.PlaySound(ViewDescription.Sound);
                return;
            }

            LocationObjectModel target = ViewDescription.ByOwner ? Action.Owner : Action.Target;
            GameObject targetGo = BattleController.LocationController.ObjectsCollection.GetLyingLocationObjectPair(target).Key;
            Manager.SoundManager.PlaySound(ViewDescription.Sound, targetGo.transform);
        }
    }
}
