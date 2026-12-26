// PORTED_CLASS: Assets.PushOutFilterComponents.BaseAvatarsPushOutFilterComponent
using Assets.Core.Models.Avatar;
using Client.Models.Filters.PushoutAvatars;
using UnityEngine;

namespace Assets.PushOutFilterComponents
{
    public abstract class BaseAvatarsPushOutFilterComponent : MonoBehaviour, IPushOutAvatarsFilter, ISerializationCallbackReceiver
    {
        private IPushOutAvatarsFilter _pushOutFilter = AllAvatarsPushOutFilter.Instance;

        // PORTED_RVA: 0x53e2ac8
        public bool CheckAvatarByFilter(AvatarDescription avatar)
        {
            return _pushOutFilter.CheckAvatarByFilter(avatar);
        }

        // PORTED_RVA: 0x53e2b70
        public void OnBeforeSerialize()
        {
        }

        // PORTED_RVA: 0x53e2b74
        public void OnAfterDeserialize()
        {
            _pushOutFilter = BuildPushOutFilter();
        }

        protected abstract IPushOutAvatarsFilter BuildPushOutFilter();

        // PORTED_RVA: 0x53e2b9c
        protected BaseAvatarsPushOutFilterComponent()
        {
        }
    }
}
