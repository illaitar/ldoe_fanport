// PORTED_CLASS: Assets.Core.Any.IStorePlatformProvider
namespace Assets.Core.Any
{
    public interface IStorePlatformProvider
    {
        bool IsGoogleAndroid();
        bool IsAnyAndroid();
        bool IsIos();
    }
}
