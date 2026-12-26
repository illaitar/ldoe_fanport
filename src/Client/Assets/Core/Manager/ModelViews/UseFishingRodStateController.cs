// PORTED_CLASS: Assets.Core.Manager.ModelViews.UseFishingRodStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Minigames;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class UseFishingRodStateController : UseButtonStateControllerBase<UseFishingRodButtonModelState>
    {
        private readonly int _glowTrigger = Animator.StringToHash("Glow");
        private bool _minigameExist;

        // PORTED_RVA: 0x58560c0
        public UseFishingRodStateController(UseFishingRodButtonModelState state, UseContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            Context.LocationModel.TriggerChanged += OnLocationTriggerChanged;
            Context.LocationModel.Minigames.OnAddMinigame += OnMinigamesChanged;
            Context.LocationModel.Minigames.OnRemoveMinigame += OnMinigamesChanged;
        }

        // PORTED_RVA: 0x5856284
        protected override void OnInit()
        {
            base.OnInit();
            UpdateStateByMinigame();
        }

        // PORTED_RVA: 0x5856358
        private void OnMinigamesChanged(IMinigame minigame)
        {
            UpdateStateByMinigame();
        }

        // PORTED_RVA: 0x58562d4
        private bool UpdateStateByMinigame()
        {
            _isAvalable = Context.LocationModel.Minigames.Items.Count > 0;
            UpdateAnimatorState();
            return _isAvalable;
        }

        // PORTED_RVA: 0x585635c
        private void OnLocationTriggerChanged(string triggerId, bool value)
        {
            if (triggerId == State.NibbllingLocationTriggerId)
            {
                if (value)
                {
                    StartGlow();
                }
                else
                {
                    StopGlow();
                }
            }
        }

        // PORTED_RVA: 0x58563ec
        private void StartGlow()
        {
            if (Container.Animator.gameObject.activeInHierarchy)
            {
                Container.Animator.SetTrigger(_glowTrigger);
            }
        }

        // PORTED_RVA: 0x5856474
        private void StopGlow()
        {
            if (Container.Animator.gameObject.activeInHierarchy)
            {
                Container.Animator.SetTrigger(_hideTrigger);
            }
        }

        // PORTED_RVA: 0x58564fc
        protected override void OnNewItemSelected(ILocationObject newitem, bool immediate)
        {
            SetIcon(GetIcon(newitem));
        }

        // PORTED_RVA: 0x585656c
        protected override bool SetAvailable(ILocationObject newitem, bool immediate)
        {
            return UpdateStateByMinigame();
        }

        // PORTED_RVA: 0x5856570
        protected override void OnDispose()
        {
            Context.LocationModel.TriggerChanged -= OnLocationTriggerChanged;
            Context.LocationModel.Minigames.OnAddMinigame -= OnMinigamesChanged;
            Context.LocationModel.Minigames.OnRemoveMinigame -= OnMinigamesChanged;
            base.OnDispose();
        }
    }
}
