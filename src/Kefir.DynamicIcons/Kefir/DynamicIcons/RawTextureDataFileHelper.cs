// PORTED_CLASS: Kefir.DynamicIcons.RawTextureDataFileHelper
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace Kefir.DynamicIcons
{
    public static class RawTextureDataFileHelper
    {
        // PORTED_RVA: 0x88aeb70
        // PORTED_RVA: 0x88af0b4
        // PORTED_RVA: 0x88af4d8
        public static async ValueTask SaveTexture(string path, Texture2D source)
        {
            byte[] data = source.GetRawTextureData();
            using (FileStream stream = new FileStream(path, FileMode.OpenOrCreate))
            {
                await stream.WriteAsync(data);
            }
        }

        // PORTED_RVA: 0x88aec84
        // PORTED_RVA: 0x88aedd8
        // PORTED_RVA: 0x88af05c
        public static async ValueTask<bool> LoadTexture(string path, TextureInfo info, Texture2D destination)
        {
            if (!File.Exists(path))
            {
                return false;
            }

            byte[] data = await File.ReadAllBytesAsync(path);
            destination.Reinitialize(info.Size, info.Size, info.Format, false);
            destination.LoadRawTextureData(data);
            destination.Apply();
            return true;
        }
    }
}
