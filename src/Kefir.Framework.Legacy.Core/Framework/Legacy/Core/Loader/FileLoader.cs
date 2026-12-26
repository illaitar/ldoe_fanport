// PORTED_CLASS: Framework.Legacy.Core.Loader.FileLoader
using System.IO;

namespace Framework.Legacy.Core.Loader
{
    public class FileLoader : Loader
    {
        private readonly string _path;

        // PORTED_RVA: 0x88ed9a0
        public FileLoader(string path)
        {
            _path = path;
        }

        // PORTED_RVA: 0x88ed9d8
        public override byte[] Load()
        {
            return File.ReadAllBytes(_path);
        }
    }
}
