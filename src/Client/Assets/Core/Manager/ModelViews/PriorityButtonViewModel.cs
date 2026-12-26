// PORTED_CLASS: Assets.Core.Manager.ModelViews.PriorityButtonViewModel
using System.Collections.Generic;
using Client.Models.References;

namespace Assets.Core.Manager.ModelViews
{
    public class PriorityButtonViewModel : ButtonViewModelBase<PriorityButtonModelState>
    {
        // PORTED_RVA: 0x5843ab4
        public List<PriorityButtonModelState> ButtonModelStates => _buttonModelStates;

        // PORTED_RVA: 0x5843a54
        public PriorityButtonViewModel(References references, ButtonViewModelDescription description)
            : base(references, description)
        {
        }
    }
}
