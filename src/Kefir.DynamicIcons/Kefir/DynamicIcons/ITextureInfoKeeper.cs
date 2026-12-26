// PORTED_CLASS: Kefir.DynamicIcons.ITextureInfoKeeper
namespace Kefir.DynamicIcons
{
    public interface ITextureInfoKeeper
    {
        void Save(string path, TextureInfo info);
        bool Load(string path, out TextureInfo info);
    }
}
