// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CatchToNetLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Property;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;
using Object = UnityEngine.Object;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class CatchToNetLocationActionView : UseProcessLocationActionView<CatchToNetLocationAction, ProcessLocationActionViewDescription>
    {
        private string _targetSize;
        private GameObject _web;
        private Animator _webAnimator;
        private CharacterController _characterController;
        private CharacterAnimatorController _animatorController;
        private static readonly int ActionWebBindKey;
        private static readonly int ActionWebBreakKey;

        // PORTED_RVA: 0x45f30f8
        static CatchToNetLocationActionView()
        {
            ActionWebBindKey = Animator.StringToHash("ActionWebBind");
            ActionWebBreakKey = Animator.StringToHash("ActionWebBreak");
        }

        // PORTED_RVA: 0x45f2870
        public CatchToNetLocationActionView(GameManager manager, BattleController battleController, CatchToNetLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x45f28e0
        protected override void OnStart()
        {
            LootProgressBarScale = ViewDescription.BarScale;
            LootProgressBarOffset = ViewDescription.BarOffset;
            _characterController = BattleController.Characters[Action.Character];
            _animatorController = _characterController.CharacterContainer.AnimatorController;
            _animatorController.ActivateWeapon(false);
            _animatorController.ActivateTool(false);
            _animatorController.StartAction(ActionWebBindKey, 0, 1f);
            CharacterModel targetCharacter = Action.Target.GetProperty<NonSerializableProperty<CharacterModel>>("character").Value;
            _targetSize = targetCharacter.AvatarDescription.SizeType;
            NetToCatchViewDescription netDescription = Manager.References.InventoryStackViews[Action.StackId].NetToCatch[_targetSize];
            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(netDescription.Addressable);
            _web = Object.Instantiate(prefab, targetCharacter.Position, Quaternion.Euler(targetCharacter.Rotation), BattleController.LocationController.CachedTransform);
            Material material = Manager.LoadManager.GetLoader(LoaderType.Other).Get<Material>(netDescription.Material);
            _web.GetComponentInChildren<Renderer>().material = material;
            _webAnimator = _web.GetComponentInChildren<Animator>();
            _webAnimator.SetTrigger(ActionWebBindKey);
            Manager.SoundManager.PlaySound("audio_sounds_rope_net");
        }

        // PORTED_RVA: 0x45f2eac
        protected override bool CheckAttachProgress()
        {
            return true;
        }

        // PORTED_RVA: 0x45f2eb4
        protected override double GetDuration()
        {
            return Action.Description.Delay;
        }

        // PORTED_RVA: 0x45f2f08
        protected override IFollowTarget GetProgressFollowTarget()
        {
            return new FollowTransformTarget(_characterController.CachedTransform, true);
        }

        // PORTED_RVA: 0x45f2f84
        protected override void OnActionComplete(ILocationAction action)
        {
            if (Action.IsCancelled || !Action.IsCaught)
            {
                _webAnimator.SetTrigger(ActionWebBreakKey);
            }

            Object.Destroy(_web, 3f);
            _animatorController.ActivateWeapon(true);
            _animatorController.ActivateTool(true);
            _animatorController.StopActionStance();
        }
    }
}
