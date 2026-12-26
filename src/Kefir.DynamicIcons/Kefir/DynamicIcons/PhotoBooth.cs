// PORTED_CLASS: Kefir.DynamicIcons.PhotoBooth`1
using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Kefir.DynamicIcons
{
    public abstract class PhotoBooth<TDescriptor> : MonoBehaviour, IPhotoBooth<TDescriptor>
        where TDescriptor : struct
    {
        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private int _iconSize = 128;

        [SerializeField]
        private bool _compressResult = true;

        private RenderTexture _target;

        // PORTED_RVA: 0x76f9608
        protected PhotoBooth()
        {
        }

        // PORTED_RVA: 0x76f92f8
        private void Awake()
        {
            if (_camera == null)
            {
                throw new NullReferenceException("PhotoBooth camera hasn't been installed");
            }

            if (_iconSize < 2)
            {
                throw new ArgumentOutOfRangeException("The icon size must be greater than 2 pixels");
            }

            _target = RenderTexture.GetTemporary(new RenderTextureDescriptor(_iconSize, _iconSize, GraphicsFormat.R8G8B8A8_UNorm, GraphicsFormat.None, 0));
        }

        public abstract void Prepare(TDescriptor descriptor);

        // PORTED_RVA: 0x76f9450
        public void Shot(TDescriptor descriptor, Texture2D destination, bool allowCompression = true)
        {
            Prepare(descriptor);
            _camera.targetTexture = _target;
            _camera.Render();
            _camera.targetTexture = null;
            Draw(destination, allowCompression && _compressResult);
        }

        // PORTED_RVA: 0x76f94d8
        internal void Draw(Texture2D destination, bool compress)
        {
            destination.Reinitialize(_target.width, _target.height, GraphicsFormat.R8G8B8A8_UNorm, false);
            RenderTexture active = RenderTexture.active;
            RenderTexture.active = _target;
            destination.ReadPixels(new Rect(0f, 0f, _target.width, _target.height), 0, 0);
            RenderTexture.active = active;
            destination.Apply();
            if (compress)
            {
                destination.Compress(true);
            }
        }

        // PORTED_RVA: 0x76f95fc
        private void OnDestroy()
        {
            RenderTexture.ReleaseTemporary(_target);
        }
    }
}
