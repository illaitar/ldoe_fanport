// PORTED_CLASS: Assets.Core.Extensions.StreamExtensions
namespace Assets.Core.Extensions
{
    public static class StreamExtensions
    {
        // PORTED_RVA: 0x5b60544
        public static void CopyTo(this global::System.IO.Stream input, global::System.IO.Stream output)
        {
            byte[] buffer = new byte[16384];
            int count;
            while ((count = input.Read(buffer, 0, buffer.Length)) > 0)
            {
                output.Write(buffer, 0, count);
            }
        }

        // PORTED_RVA: 0x5b60624
        public static byte[] ReadFully(this global::System.IO.Stream input)
        {
            using (global::System.IO.MemoryStream memoryStream = new global::System.IO.MemoryStream())
            {
                input.CopyTo(memoryStream);
                return memoryStream.ToArray();
            }
        }
    }
}
