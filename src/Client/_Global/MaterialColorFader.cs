// PORTED_CLASS: MaterialColorFader
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class MaterialColorFader : global::UnityEngine.MonoBehaviour
{
    private static readonly int ColorId = global::UnityEngine.Shader.PropertyToID("_Color");
    private bool _show;
    private bool _isFinish;
    private float fadeAmount;
    private global::UnityEngine.Renderer[] _childRenderers;
    private global::UnityEngine.Color[] _baseColors;
    private global::UnityEngine.MaterialPropertyBlock _propertyBlock;
    private global::UnityEngine.Coroutine coroutine;

    // PORTED_RVA: 0x44a3c9c
    public MaterialColorFader()
    {
    }

    // PORTED_RVA: 0x44a3544
    private void Awake()
    {
        _childRenderers = new global::UnityEngine.Renderer[transform.childCount];
        _baseColors = new global::UnityEngine.Color[transform.childCount];
        _propertyBlock = new global::UnityEngine.MaterialPropertyBlock();

        for (int i = 0; i < transform.childCount; i++)
        {
            global::UnityEngine.Renderer r = transform.GetChild(i).GetComponent<global::UnityEngine.Renderer>();
            _childRenderers[i] = r;
            if (r != null)
            {
                global::UnityEngine.Material mat = r.sharedMaterial;
                if (mat != null && mat.HasProperty(ColorId))
                {
                    _baseColors[i] = mat.GetColor(ColorId);
                }
                else
                {
                    _baseColors[i] = global::UnityEngine.Color.white;
                }
            }
        }

        fadeAmount = 0f;
        _isFinish = true;
    }

    // PORTED_RVA: 0x44a3874
    private void Update()
    {
        if (_show)
        {
            if (_isFinish)
            {
                return;
            }
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }
            coroutine = StartCoroutine(FadeIn());
        }
        else if (!_isFinish)
        {
            if (coroutine != null)
            {
                StopCoroutine(coroutine);
            }
            coroutine = StartCoroutine(FadeOut());
        }
    }

    // PORTED_RVA: 0x44a3934
    private global::System.Collections.IEnumerator FadeIn()
    {
        for (float f = fadeAmount; f <= 1f; f += 0.15f)
        {
            fadeAmount = f;
            ApplyAlpha(f);
            yield return new global::UnityEngine.WaitForEndOfFrame();
        }
        _isFinish = true;
    }

    // PORTED_RVA: 0x44a39a0
    private global::System.Collections.IEnumerator FadeOut()
    {
        for (float f = fadeAmount; f >= 0f; f -= 0.15f)
        {
            fadeAmount = f;
            ApplyAlpha(f);
            yield return new global::UnityEngine.WaitForEndOfFrame();
        }

        for (int i = 0; i < _childRenderers.Length; i++)
        {
            if (_childRenderers[i] != null)
            {
                _childRenderers[i].enabled = false;
            }
        }
        _isFinish = true;
    }

    // PORTED_RVA: 0x44a3a0c
    public void ShowFalse()
    {
        _show = false;
        _isFinish = false;
    }

    // PORTED_RVA: 0x44a3a14
    public void ShowTrue()
    {
        for (int i = 0; i < _childRenderers.Length; i++)
        {
            if (_childRenderers[i] != null)
            {
                _childRenderers[i].enabled = true;
            }
        }
        _show = true;
        _isFinish = false;
    }

    // PORTED_RVA: 0x44a3b38
    private void ApplyAlpha(float alpha)
    {
        for (int i = 0; i < _childRenderers.Length; i++)
        {
            global::UnityEngine.Renderer r = _childRenderers[i];
            if (r != null)
            {
                r.GetPropertyBlock(_propertyBlock);
                global::UnityEngine.Color baseColor = _baseColors[i];
                _propertyBlock.SetColor(ColorId, new global::UnityEngine.Color(baseColor.r, baseColor.g, baseColor.b, alpha));
                r.SetPropertyBlock(_propertyBlock);
            }
        }
    }
}
