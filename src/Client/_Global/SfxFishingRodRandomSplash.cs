// PORTED_CLASS: SfxFishingRodRandomSplash
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class SfxFishingRodRandomSplash : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.ParticleSystem[] particles;
    public float maxTime;
    public float timer;
    private float playTimer;
    private bool isPlay;
    public bool isChanged;

    // PORTED_RVA: 0x44af994
    private void Update()
    {
        if (!isChanged)
        {
            timer = global::UnityEngine.Random.Range(0f, maxTime - 3f);
            isPlay = true;
            isChanged = true;
            for (int i = 0; i < particles.Length; i++)
            {
                particles[i].Play();
            }
        }

        timer = global::UnityEngine.Mathf.Min(timer + global::UnityEngine.Time.deltaTime, maxTime);
        if (timer == maxTime)
        {
            isChanged = false;
        }

        if (isPlay)
        {
            playTimer = global::UnityEngine.Mathf.Min(playTimer + global::UnityEngine.Time.deltaTime, 3f);
            if (playTimer == 3f)
            {
                isPlay = false;
                playTimer = 0f;
                for (int i = 0; i < particles.Length; i++)
                {
                    particles[i].Stop();
                }
            }
        }
    }

    // PORTED_RVA: 0x44afad0
    public SfxFishingRodRandomSplash()
    {
    }
}
