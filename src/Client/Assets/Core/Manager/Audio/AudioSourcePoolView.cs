// PORTED_CLASS: Assets.Core.Manager.Audio.AudioSourcePoolView
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Manager.Audio
{
    public class AudioSourcePoolView : MonoBehaviour
    {
        [SerializeField]
        private AudioSourceView _prefab;
        [SerializeField]
        private Transform _parent;
        [SerializeField]
        private List<AudioSourceView> _views = new List<AudioSourceView>();
        private Queue<AudioSourceView> _pool;

        // PORTED_RVA: 0x58bcb04
        public void Init()
        {
            _pool = new Queue<AudioSourceView>();
            foreach (AudioSourceView view in _views)
            {
                _pool.Enqueue(view);
                view.GetComponent<SoundSource>().enabled = false;
            }
        }

        // PORTED_RVA: 0x58bd604
        public AudioSourceView Get()
        {
            if (_pool == null)
            {
                Init();
            }
            if (_pool.Count == 0)
            {
                AudioSourceView audioSourceView = Instantiate(_prefab, _parent, false);
                audioSourceView.GetComponent<SoundSource>().enabled = false;
                _pool.Enqueue(audioSourceView);
            }
            AudioSourceView item = _pool.Dequeue();
            item.gameObject.SetActive(true);
            item.GetComponent<SoundSource>().enabled = false;
            return item;
        }

        // PORTED_RVA: 0x58bd778
        public void Free(AudioSourceView item)
        {
            Reset(item);
            _pool.Enqueue(item);
        }

        // PORTED_RVA: 0x58bd7d8
        private void Reset(AudioSourceView item)
        {
            item.gameObject.SetActive(false);
            item.SoundSource.SetToDefault();
        }

        // PORTED_RVA: 0x58bcd38
        public void Dispose()
        {
            foreach (AudioSourceView item in _pool)
            {
                Reset(item);
            }
            _pool.Clear();
        }

        // PORTED_RVA: 0x58bd89c
        public AudioSourcePoolView()
        {
        }
    }
}
