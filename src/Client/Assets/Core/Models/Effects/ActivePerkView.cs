// PORTED_CLASS: Assets.Core.Models.Effects.ActivePerkView
namespace Assets.Core.Models.Effects
{
    public sealed class ActivePerkView : IActivePerkView
    {
        // PORTED_RVA: 0x5dded9c
        public string Icon { get; }

        // PORTED_RVA: 0x5ddeda4
        public string Caption { get; }

        // PORTED_RVA: 0x5ddedac
        public string Description { get; }

        // PORTED_RVA: 0x5ddedb4
        public string[] DescriptionParameters { get; }

        // PORTED_RVA: 0x5ddedbc
        public bool ShowArrow { get; }

        // PORTED_RVA: 0x5ddedc4
        public ActivePerkView(
            string icon,
            string caption,
            string description,
            string[] descriptionParameters = null,
            bool showArrow = false)
        {
            Icon = icon;
            Caption = caption;
            Description = description;
            DescriptionParameters = descriptionParameters;
            ShowArrow = showArrow;
        }
    }
}
