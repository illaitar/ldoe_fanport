// PORTED_CLASS: Assets.Core.Game.Dialogs.Extractor.ExtractorDifficultyContainer
using Assets.Core.Game.UI.State;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Extractor
{
    public class ExtractorDifficultyContainer : MonoBehaviour
    {
        // PORTED_RVA: 0x517ef34
        // PORTED_RVA: 0x517ef3c
        [field: SerializeField]
        public GameObject Root { get; private set; }

        // PORTED_RVA: 0x517ef44
        // PORTED_RVA: 0x517ef4c
        [field: SerializeField]
        public Button SelectButton { get; private set; }

        // PORTED_RVA: 0x517ef54
        // PORTED_RVA: 0x517ef5c
        [field: SerializeField]
        public Localize NameTerm { get; private set; }

        // PORTED_RVA: 0x517ef64
        // PORTED_RVA: 0x517ef6c
        [field: SerializeField]
        public Localize DescriptionTerm { get; private set; }

        // PORTED_RVA: 0x517ef74
        // PORTED_RVA: 0x517ef7c
        [field: SerializeField]
        public StateElementBase DifficultyState { get; private set; }

        // PORTED_RVA: 0x517ef84
        // PORTED_RVA: 0x517ef8c
        [field: SerializeField]
        public StateElementBase SelectedLockedState { get; private set; }

        // PORTED_RVA: 0x517ef94
        // PORTED_RVA: 0x517ef9c
        [field: SerializeField]
        public StateElementBase PreviewSelectedState { get; private set; }

        // PORTED_RVA: 0x517efa4
        public ExtractorDifficultyContainer()
        {
        }
    }
}
