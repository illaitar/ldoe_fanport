// PORTED_CLASS: Assets.Core.Game.Battle.Character.KMBakerMonoDebug
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;
using System.Threading.Tasks;

namespace Assets.Core.Game.Battle.Character
{
    public class KMBakerMonoDebug : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _prefab;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.Transform _container;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.SkinnedMeshRenderer _skinnedMeshRenderer;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _button;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Button _applyButton;
        private readonly global::System.Collections.Generic.List<global::UnityEngine.GameObject> _spawnedCells = new global::System.Collections.Generic.List<global::UnityEngine.GameObject>();
        private readonly global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D>> _cachedData = new global::System.Collections.Generic.List<global::System.ValueTuple<global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D>>();

        // PORTED_RVA: 0x4bc7324
        public void Start()
        {
            _button.onClick.AddListener(ClearSpawnedCells);
            _applyButton.onClick.AddListener(ApplyData);
            global::Assets.Core.Game.Battle.Character.KMBaker.OnApplyTextureAtlasesEvent += KmBakerOnApplyTextureAtlasesEvent;
        }

        // PORTED_RVA: 0x4bc7484
        private async void ApplyData()
        {
            if (_skinnedMeshRenderer == null || _cachedData.Count <= 0)
            {
                return;
            }

            global::UnityEngine.Material material = new global::UnityEngine.Material(_skinnedMeshRenderer.material);
            global::System.ValueTuple<global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D> data = _cachedData.Last();
            global::Assets.Core.Game.Battle.Character.KMBaker.ApplyTexturesToTargetMaterial(material, data.Item1, data.Item2, data.Item3, data.Item4, false, default);
            _skinnedMeshRenderer.material = material;
            await Task.Yield();
            await Task.Yield();
            await Task.Delay(2000);
        }

        // PORTED_RVA: 0x4bc7528
        private void ClearSpawnedCells()
        {
            foreach (global::UnityEngine.GameObject cell in _spawnedCells)
            {
                global::UnityEngine.Object.Destroy(cell);
            }

            _spawnedCells.Clear();
            _cachedData.Clear();
        }

        // PORTED_RVA: 0x4bc76ec
        private void KmBakerOnApplyTextureAtlasesEvent(object sender, global::System.ValueTuple<global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D> e)
        {
            global::UnityEngine.GameObject cell = global::UnityEngine.Object.Instantiate(_prefab, _container, false);
            cell.SetActive(true);
            cell.GetComponent<global::UnityEngine.UI.RawImage>().texture = e.Item1;
            _spawnedCells.Add(cell);
            _cachedData.Add(e);
        }

        // PORTED_RVA: 0x4bc78d4
        public KMBakerMonoDebug()
        {
        }
    }
}
