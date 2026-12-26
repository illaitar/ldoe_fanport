// PORTED_CLASS: Models.Message.CraftMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class CraftMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _recipe = new StringProperty("recipe");

        // PORTED_RVA: 0x8b1a8d8
        public CraftMessage(string recipe)
            : base("craft")
        {
            AddProperties();
            _recipe.Value = recipe;
        }

        // PORTED_RVA: 0x8b1a9c0
        private void AddProperties()
        {
            _data.AddProperty(_recipe);
        }
    }
}
