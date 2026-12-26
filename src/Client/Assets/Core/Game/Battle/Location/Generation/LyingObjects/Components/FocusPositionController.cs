// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.FocusPositionController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class FocusPositionController : global::UnityEngine.MonoBehaviour
    {
        private bool _inited;
        private global::Assets.Core.Models.Characters.CharacterModel _character;
        private global::UnityEngine.Transform _locationObject;
        private bool _activated;
        private bool _focusOnObject;

        // PORTED_RVA: 0x4b079e0
        public void Init(global::Assets.Core.Models.Characters.CharacterModel character, global::UnityEngine.Transform locationObject, bool focusOnObject)
        {
            _character = character;
            _locationObject = locationObject;
            _focusOnObject = focusOnObject;
            _inited = true;
        }

        // PORTED_RVA: 0x4b0cda4
        public void SetActivated(bool activated)
        {
            _activated = activated;
        }

        // PORTED_RVA: 0x4b0cdac
        private void Update()
        {
            if (_inited && _activated)
            {
                transform.position = _focusOnObject ? _locationObject.position : (_character.Position + _locationObject.position) * 0.5f;
            }
        }

        // PORTED_RVA: 0x4b08308
        public void Dispose()
        {
            _inited = false;
        }

        // PORTED_RVA: 0x4b0ce88
        public FocusPositionController()
        {
        }
    }
}
