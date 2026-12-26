// PORTED_CLASS: Kefir.DynamicIcons.IPhotoBoothResolver
namespace Kefir.DynamicIcons
{
    public interface IPhotoBoothResolver
    {
        IPhotoBooth<T> Get<T>(string id);
    }
}
