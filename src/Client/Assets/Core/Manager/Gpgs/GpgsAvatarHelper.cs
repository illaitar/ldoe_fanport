// PORTED_CLASS: Assets.Core.Manager.Gpgs.GpgsAvatarHelper
namespace Assets.Core.Manager.Gpgs
{
    public static class GpgsAvatarHelper
    {
        // PORTED_RVA: 0x589436c
        public static bool HasTag(global::Assets.Core.Manager.GameManager manager, string avatarId, string tag)
        {
            if (string.IsNullOrEmpty(avatarId) || string.IsNullOrEmpty(tag) || manager == null)
            {
                return false;
            }

            if (manager.References?.Avatars == null)
            {
                return false;
            }

            if (!manager.References.Avatars.TryGetValue(avatarId, out global::Assets.Core.Models.Avatar.AvatarDescription avatarDescription))
            {
                return false;
            }

            return avatarDescription.Tags.Contains(tag);
        }
    }
}
