// PORTED_CLASS: TMPro.TextPoolItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace TMPro
{
    public class TextPoolItem
    {
        public int Size;
        public string OwnerPath;
        public bool FromPool;

        public TextMeshProUGUI Text
        {
            // PORTED_RVA: 0x5105334
            get;
            // PORTED_RVA: 0x510533c
            private set;
        }

        // PORTED_RVA: 0x5105344
        public TextPoolItem(TextMeshProUGUI text, bool fromPool, int size = -1)
        {
            Text = text;
            Size = size;
            FromPool = fromPool;
        }

        // PORTED_RVA: 0x5105390
        public void Prepare()
        {
            if (!Text.IsDestroyed())
            {
                Text.enabled = true;
                Text.maxVisibleCharacters = int.MaxValue;
            }
        }

        // PORTED_RVA: 0x51053e4
        public void Release()
        {
            if (!Text.IsDestroyed())
            {
                if (Text.canvasRenderer != null)
                {
                    Text.canvasRenderer.Clear();
                }

                Text.maxVisibleCharacters = 0;
                Text.enabled = false;
            }
        }

        // PORTED_RVA: 0x51054c4
        public void Destroy()
        {
            if (Text != null)
            {
                Text.enabled = false;
                Object.Destroy(Text.gameObject);
                Text = null;
            }
        }
    }
}
