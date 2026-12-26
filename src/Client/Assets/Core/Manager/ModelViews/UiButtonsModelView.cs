// PORTED_CLASS: Assets.Core.Manager.ModelViews.UiButtonsModelView
using System.Collections.Generic;
using Assets.Core.Factory;
using Client.Models.References;

namespace Assets.Core.Manager.ModelViews
{
    public class UiButtonsModelView
    {
        private Dictionary<string, IButtonViewModel> _buttons = new Dictionary<string, IButtonViewModel>();

        // PORTED_RVA: 0x5854a00
        public UiButtonsModelView(References references)
        {
            foreach (KeyValuePair<string, ButtonViewModelDescription> pair in references.ButtonModelViews)
            {
                IButtonViewModel button = FactoryManager.Factory.Build<IButtonViewModel>(pair.Value.Type, new object[] { references, pair.Value });
                _buttons.Add(pair.Key, button);
            }
        }

        // PORTED_RVA: 0x68cc2a4
        public TButton GetButton<TButton>(string buttonId) where TButton : IButtonViewModel
        {
            return (TButton)_buttons[buttonId];
        }
    }
}
