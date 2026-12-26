namespace Assets.Core.UI.Common.ResourceView.Formatters
{
    public struct ResourceViewTooltipInfo
    {
        public readonly string Caption;
        public readonly string Description;
        public readonly bool UseLocalization;

        // PORTED_RVA: 0x53e7da8
        public ResourceViewTooltipInfo(string caption, string description, bool useLocalization = false)
        {
            Caption = caption;
            Description = description;
            UseLocalization = useLocalization;
        }
    }
}
