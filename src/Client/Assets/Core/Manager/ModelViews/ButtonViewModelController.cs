// PORTED_CLASS: Assets.Core.Manager.ModelViews.ButtonViewModelController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class ButtonViewModelController : ButtonViewModelControllerBase<ButtonViewModel>
    {
        // PORTED_RVA: 0x5837a6c
        public ButtonViewModelController(ButtonViewModel viewModel, PushButtonContainer container, BattleContext context, BattleController battleController, CharacterModel character)
            : base(viewModel, container, context, battleController, character)
        {
        }

        // PORTED_RVA: 0x5837af4
        protected override void ChangeState()
        {
            for (var i = 0; i < _viewModel.ButtonModelStates.Count; i++)
            {
                var state = _viewModel.ButtonModelStates[i];
                if (state.Check(_context, _characterModel))
                {
                    _viewModel.SetNewState(state);
                    return;
                }
            }
        }
    }
}
