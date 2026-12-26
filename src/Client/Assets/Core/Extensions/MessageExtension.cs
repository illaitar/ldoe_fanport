// PORTED_CLASS: Assets.Core.Extensions.MessageExtension
namespace Assets.Core.Extensions
{
    public static class MessageExtension
    {
        // PORTED_RVA: 0x5b5f960
        public static string GetExtendedType(this global::Framework.Legacy.Core.Message.IMessage message)
        {
            if (message is global::Models.Message.ServerHybridActionMessage hybridActionMessage)
            {
                return hybridActionMessage.ActionId.ToString();
            }
            return message.Type;
        }
    }
}
