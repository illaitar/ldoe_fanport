// PORTED_CLASS: Assets.Core.Manager.ModelViews.ButtonViewModel
using System.Collections.Generic;
using Client.Models.References;

namespace Assets.Core.Manager.ModelViews
{
    public class ButtonViewModel : ButtonViewModelBase<ButtonModelState>
    {
        // PORTED_RVA: 0x5837a04
        public List<ButtonModelState> ButtonModelStates => _buttonModelStates;

        // PORTED_RVA: 0x5837a0c
        public ButtonViewModel(References references, ButtonViewModelDescription description)
            : base(references, description)
        {
        }
    }
}
