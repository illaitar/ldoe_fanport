// PORTED_CLASS: Assets.Core.Models.Builder.Rooms.SpecializationMarkContainer
using UnityEngine;

namespace Assets.Core.Models.Builder.Rooms
{
    public class SpecializationMarkContainer : MonoBehaviour
    {
        [SerializeField]
        private GameObject _root;

        [SerializeField]
        private SpriteRenderer _spriteRenderer;

        // PORTED_RVA: 0x5ec2548
        public void SetSprite(Sprite sprite)
        {
            _spriteRenderer.sprite = sprite;
        }

        // PORTED_RVA: 0x5ec2560
        public void SetSafeActive(bool state)
        {
            if (_root.activeSelf != state)
            {
                _root.SetActive(state);
            }
        }

        // PORTED_RVA: 0x5ec256c
        public void SetPosition(Vector3 position)
        {
            _root.transform.position = position;
        }

        // PORTED_RVA: 0x5ec25bc
        public SpecializationMarkContainer()
        {
        }
    }
}
