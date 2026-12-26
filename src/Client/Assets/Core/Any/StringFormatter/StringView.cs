// PORTED_CLASS: Assets.Core.Any.StringFormatter.StringView
#pragma warning disable 0660, 0661

namespace Assets.Core.Any.StringFormatter
{
    public unsafe struct StringView
    {
        public static readonly StringView Empty;
        public readonly char* Data;
        public readonly int Length;

        // PORTED_RVA: 0x533dd54
        static StringView()
        {
            Empty = default;
        }

        public bool IsEmpty
        {
            // PORTED_RVA: 0x533a5f0
            get => Length == 0;
        }

        // PORTED_RVA: 0x533dc54
        public StringView(char* data, int length)
        {
            Data = data;
            Length = length;
        }

        // PORTED_RVA: 0x533dc60
        public static bool operator ==(StringView lhs, string rhs)
        {
            if (rhs.Length != lhs.Length)
            {
                return false;
            }

            fixed (char* ptr = rhs)
            {
                char* a = lhs.Data;
                char* b = ptr;
                for (int i = lhs.Length; i > 0; i--)
                {
                    if (*a++ != *b++)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        // PORTED_RVA: 0x533dcdc
        public static bool operator !=(StringView lhs, string rhs)
        {
            return !(lhs == rhs);
        }
    }
}
