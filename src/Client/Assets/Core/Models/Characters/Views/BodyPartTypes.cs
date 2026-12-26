// PORTED_CLASS: Assets.Core.Models.Characters.Views.BodyPartTypes

namespace Assets.Core.Models.Characters.Views
{
    public struct BodyPartTypes
    {
        public static readonly string HEAD;
        public static readonly string MASK;
        public static readonly string CHEST;
        public static readonly string LEGS;
        public static readonly string BOOTS;
        public static readonly string BACKPACK;
        public static readonly string HAIR;
        public static readonly string BEARD;
        public static readonly string QUICK;

        // PORTED_RVA: 0x5e4d48c
        static BodyPartTypes()
        {
            HEAD = "head";
            MASK = "mask";
            CHEST = "chest";
            LEGS = "legs";
            BOOTS = "boots";
            BACKPACK = "backpack";
            HAIR = "hair";
            BEARD = "beard";
            QUICK = "quick";
        }
    }
}
