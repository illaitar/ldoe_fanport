// PORTED_CLASS: Assets.Core.Manager.ModelViews.PriorityButtonViewModelController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class PriorityButtonViewModelController : ButtonViewModelControllerBase<PriorityButtonViewModel>
    {
        // PORTED_RVA: 0x5843abc
        public PriorityButtonViewModelController(PriorityButtonViewModel viewModel, PushButtonContainer container, BattleContext context, BattleController battleController, CharacterModel character)
            : base(viewModel, container, context, battleController, character)
        {
        }

        // PORTED_RVA: 0x5843b44
        protected override void ChangeState()
        {
            int maxPriority = int.MinValue;
            PriorityButtonModelState selectedState = null;

            foreach (PriorityButtonModelState state in _viewModel.ButtonModelStates)
            {
                if (state.Priority > maxPriority && state.Check(_context, _characterModel))
                {
                    selectedState = state;
                    maxPriority = state.Priority;
                }
            }

            if (selectedState != null)
            {
                _viewModel.SetNewState(selectedState);
            }
        }
    }
}
