// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CustomSkinControllers.Containers.SmilingBackpackUIPreviewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.CustomSkinControllers.Containers
{
    public class SmilingBackpackUIPreviewController : MonoBehaviour
    {
        [SerializeField]
        private Renderer _renderer;

        [SerializeField]
        private string _shaderTextureKey;

        [SerializeField]
        private List<SmilingBackpackReaction> _reactions;

        [SerializeField]
        private float _duration;

        private readonly IDictionary<string, SmilingBackpackReactionView> _reactionsDict = new Dictionary<string, SmilingBackpackReactionView>();
        private float _timer;

        // PORTED_RVA: 0x5e5b76c
        public SmilingBackpackUIPreviewController()
        {
        }

        // PORTED_RVA: 0x5e5b2c4
        private void Awake()
        {
            BundleLoader loader = GameManager.Instance.LoadManager.GetLoader(LoaderType.Shop);
            FillReactions(loader);
        }

        // PORTED_RVA: 0x5e5b344
        private void FillReactions(BundleLoader loader)
        {
            _reactionsDict.Clear();
            foreach (SmilingBackpackReaction reaction in _reactions)
            {
                Texture texture = loader.Get<Texture>(reaction.Path);
                _reactionsDict[reaction.ReactionId] = new SmilingBackpackReactionView(reaction.ReactionId, _shaderTextureKey, texture);
            }
        }

        // PORTED_RVA: 0x5e5b618
        private void Start()
        {
            DrawNextReaction();
        }

        // PORTED_RVA: 0x5e5b61c
        private void DrawNextReaction()
        {
            SmilingBackpackReaction reaction = _reactions[Random.Range(0, _reactions.Count)];
            _reactionsDict[reaction.ReactionId].Play(_renderer);
            _timer = _duration;
        }

        // PORTED_RVA: 0x5e5b728
        private void Update()
        {
            _timer -= Time.deltaTime;
            if (_timer <= 0f)
            {
                DrawNextReaction();
            }
        }
    }
}
