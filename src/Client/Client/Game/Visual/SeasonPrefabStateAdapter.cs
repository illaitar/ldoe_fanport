// PORTED_CLASS: Client.Game.Visual.SeasonPrefabStateAdapter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Client.Game.Visual
{
    public class SeasonPrefabStateAdapter : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateElementBase _state;
        [global::UnityEngine.SerializeField]
        private bool _ignoreSeasonUnderRoof;

        // PORTED_RVA: 0x4ec0020
        protected void Awake()
        {
            global::Client.Game.Visual.SeasonLocationStateStorage.Register(this);
        }

        // PORTED_RVA: 0x4ec0074
        protected void OnDestroy()
        {
            global::Client.Game.Visual.SeasonLocationStateStorage.UnRegister(this);
        }

        // PORTED_RVA: 0x4ebfa78
        public void SetState(string seasonId)
        {
            if (_ignoreSeasonUnderRoof && IsUnderRoof())
            {
                return;
            }

            _state.SetState(seasonId);
        }

        // PORTED_RVA: 0x4ebfea8
        public void SetState(int stateId)
        {
            if (_ignoreSeasonUnderRoof && IsUnderRoof())
            {
                return;
            }

            _state.State = stateId;
        }

        // PORTED_RVA: 0x4ec01e8
        public void SetState(global::Assets.Core.Game.UI.State.StateElementBase state)
        {
            _state = state;
        }

        // PORTED_RVA: 0x4ec01f0
        public void SetIgnoreSeasonUnderRoof(bool ignore)
        {
            _ignoreSeasonUnderRoof = ignore;
        }

        // PORTED_RVA: 0x4ec00c8
        private bool IsUnderRoof()
        {
            global::UnityEngine.Collider[] colliders = global::UnityEngine.Physics.OverlapSphere(transform.position, 0f);
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].TryGetComponent<global::Assets.Core.Any.HideTop>(out _))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4ec01f8
        public SeasonPrefabStateAdapter()
        {
        }
    }
}
