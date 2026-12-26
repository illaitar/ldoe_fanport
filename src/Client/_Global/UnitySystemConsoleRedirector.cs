// PORTED_CLASS: UnitySystemConsoleRedirector
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public static class UnitySystemConsoleRedirector
{
    // PORTED_CLASS: UnitySystemConsoleRedirector+UnityTextWriter
    private class UnityTextWriter : global::System.IO.TextWriter
    {
        private global::System.Text.StringBuilder buffer = new global::System.Text.StringBuilder();

        public override global::System.Text.Encoding Encoding
        {
            // PORTED_RVA: 0x44c93f0
            get => global::System.Text.Encoding.Default;
        }

        // PORTED_RVA: 0x44c92e0
        public override void Flush()
        {
            buffer.Clear();
        }

        // PORTED_RVA: 0x44c92fc
        public override void Write(string value)
        {
            buffer.Append(value);
            if (value != null && value.Length > 0 && value[value.Length - 1] == '\n')
            {
                Flush();
            }
        }

        // PORTED_RVA: 0x44c936c
        public override void Write(char value)
        {
            buffer.Append(value);
            if (value == '\n')
            {
                Flush();
            }
        }

        // PORTED_RVA: 0x44c93c0
        public override void Write(char[] value, int index, int count)
        {
            Write(new string(value, index, count));
        }

        // PORTED_RVA: 0x44c9248
        public UnityTextWriter()
        {
        }
    }

    // PORTED_RVA: 0x44c91d0
    public static void Redirect()
    {
        global::System.Console.SetOut(new UnityTextWriter());
    }
}
