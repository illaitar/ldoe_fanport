// PORTED_CLASS: Assets.Core.Manager.IAPManagers.StoreHelpers
namespace Assets.Core.Manager.IAPManagers
{
    public static class StoreHelpers
    {
        // PORTED_RVA: 0x58611f4
        public static global::System.ValueTuple<bool, string, string, string> GetRuSkuName(global::Assets.Core.Manager.GameManager gameManager)
        {
            (string descriptionId, string name) = gameManager.Player.TempModelsCollection.Get<global::Assets.Core.Manager.IAPManagers.Models.PaymentsManagerModel>("PaymentsManagerModel").PaymentSession.GetDescriptionIdAndName();
            if (string.IsNullOrEmpty(name))
            {
                return new global::System.ValueTuple<bool, string, string, string>(false, string.Empty, string.Empty, string.Empty);
            }

            string translation = global::I2.Loc.LocalizationManager.GetTermTranslation(name, true, 0, true, false, null, "Russian", true)
                .Replace("\r", " ")
                .Replace("\n", " ");
            return new global::System.ValueTuple<bool, string, string, string>(true, descriptionId, translation, $"{translation} ({descriptionId})");
        }
    }
}
