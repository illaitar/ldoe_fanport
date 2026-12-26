// PORTED_CLASS: Models.Message.UserCraftMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class UserCraftMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _recipe = new StringProperty("recipe");

        // PORTED_RVA: 0x8b24268
        public UserCraftMessage(string recipe) : base("user_craft")
        {
            AddProperties();
            _recipe.Value = recipe;
        }

        // PORTED_RVA: 0x8b24350
        private void AddProperties()
        {
            _data.AddProperty(_recipe);
        }
    }
}
