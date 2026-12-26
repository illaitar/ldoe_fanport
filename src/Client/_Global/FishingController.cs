// PORTED_CLASS: FishingController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class FishingController : global::UnityEngine.MonoBehaviour
{
    private const string progressSfxId = "prefab_sfx_WaterImpactMediumLoop";
    private const string nibblingSfxId = "prefab_sfx_WaterImpactMediumLoop";
    public global::UnityEngine.Transform[] animatorJoints;
    public global::UnityEngine.Transform[] rigidBodyJoints;
    public global::UnityEngine.Transform[] rodJoints;
    public global::UnityEngine.Transform[] fishingLineAnimatorJoints;
    public global::UnityEngine.Transform[] fishingLineJoints;
    public global::UnityEngine.Transform bobberJointTransform;
    public global::UnityEngine.Transform bobberRigidbodyTransform;
    public global::UnityEngine.Transform bobberAnimationTransform;
    public global::UnityEngine.Transform bobberAnimationRootTransform;
    public global::UnityEngine.Transform fishingLineAnimationRootTransform;
    public global::UnityEngine.Transform rodParentTransform;
    [global::UnityEngine.Space]
    public global::UnityEngine.Animator fishingRodAnimator;
    public global::UnityEngine.Animator bobberAnimator;
    public global::UnityEngine.Animator targetAnimator;
    public global::UnityEngine.Animator fishingLineAnimator;
    [global::UnityEngine.Space]
    public float fishingLineBeam;
    public float lastProgress;
    public float deltaProgress;
    public global::UnityEngine.AnimationCurve fishingLineBeamCurve;
    public float startBobberDistance;
    public float endBobberDistance;
    private float fishingProgress;
    private global::Assets.Core.Manager.GameManager _manager;
    private global::UnityEngine.Transform characterTransform;
    private global::Assets.Core.GameCache.FishingRodFishPoolItemController controller;
    private global::Assets.Core.Any.SfxInstanceController progressSfxContoller;
    private global::Assets.Core.Any.SfxInstanceController nibblingSfxController;
    private bool isMinigame;
    [global::UnityEngine.Space]
    public global::UnityEngine.Rigidbody rigidbodyRodRB;
    public global::UnityEngine.Transform rigidbodyRodTransform;
    public global::UnityEngine.Transform rigidbodyRootRodTransform;
    public global::UnityEngine.Transform rodTarget;
    public global::UnityEngine.Transform rodTargetContainer;
    public float rodTargetDistance = 2.5f;
    public float rigidRodForce = 10f;
    private global::UnityEngine.Vector3 rodStart;
    private global::UnityEngine.Vector3 rodCenter;
    private global::UnityEngine.Vector3 rodEnd;
    [global::UnityEngine.Space]
    private global::UnityEngine.Vector3[] rodPartsLenght;
    private float[] rodPartsBendCoeff;
    [global::UnityEngine.Space]
    public global::UnityEngine.LineRenderer fishingLine;
    [global::UnityEngine.Range(0f, 1f)]
    private float animationBlendValue;
    private bool isMiniGame;
    private global::UnityEngine.Coroutine startDelayCoroutine;
    public float startSpeedScale;
    public float endSpeedScale;

    // PORTED_RVA: 0x44af654
    public FishingController()
    {
    }

    // PORTED_RVA: 0x44ad948
    private void Start()
    {
        RigidbodyControllerSetup();
        _manager = global::Assets.Core.Manager.GameManager.Instance;
        fishingLine.positionCount = fishingLineJoints.Length;
    }

    // PORTED_RVA: 0x44ad9d4
    private void RigidbodyControllerSetup()
    {
        rodPartsLenght = new global::UnityEngine.Vector3[rodJoints.Length];
        rodStart = rodJoints[0].localPosition;
        rodPartsBendCoeff = new float[rodJoints.Length];
        for (int i = 0; i < rodJoints.Length; i++)
        {
            rodEnd += rodJoints[i].localPosition;
            rodPartsLenght[i] = rodEnd;
        }
        for (int i = 0; i < rodPartsLenght.Length; i++)
        {
            float t = rodPartsLenght[i].magnitude / rodEnd.magnitude;
            rodPartsBendCoeff[i] = t * t * (3f - t) * 0.5f;
        }
        rodCenter = rodEnd * 0.5f;
        rigidbodyRodRB.centerOfMass = rodCenter;
    }

    // PORTED_RVA: 0x44adcc4
    private void Update()
    {
        UpdateBeam();
    }

    // PORTED_RVA: 0x44adcc8
    private void UpdateBeam()
    {
        for (int i = 0; i < rigidBodyJoints.Length; i++)
        {
            rigidBodyJoints[i].rotation = global::UnityEngine.Quaternion.Lerp(
                rigidbodyRootRodTransform.rotation,
                rigidbodyRodTransform.rotation,
                rodPartsBendCoeff[i]);
        }
    }

    // PORTED_RVA: 0x44addb4
    private void FixedUpdate()
    {
        RigidbodyRodTargetForce();
    }

    // PORTED_RVA: 0x44addb8
    private void RigidbodyRodTargetForce()
    {
        global::UnityEngine.Vector3 tipWorld = rigidbodyRodTransform.position + rigidbodyRodTransform.TransformDirection(rodEnd);
        global::UnityEngine.Vector3 force = (rodTarget.position - tipWorld) * rigidRodForce * (1f - fishingLineBeam);
        rigidbodyRodRB.AddForceAtPosition(force, tipWorld);
    }

    // PORTED_RVA: 0x44ade84
    private void LateUpdate()
    {
        AnimationBlending();
    }

    // PORTED_RVA: 0x44ade88
    private void AnimationBlending()
    {
        if (characterTransform != null)
        {
            bobberAnimationRootTransform.position = characterTransform.position;
            bobberAnimationRootTransform.rotation = characterTransform.rotation;
            bobberJointTransform.position = characterTransform.position;
            bobberJointTransform.rotation = characterTransform.rotation;
            fishingLineAnimationRootTransform.position = characterTransform.position;
            fishingLineAnimationRootTransform.rotation = characterTransform.rotation;
        }

        if (progressSfxContoller != null)
        {
            progressSfxContoller.transform.position = rodTarget.position;
        }

        if (isMiniGame)
        {
            animationBlendValue = global::UnityEngine.Mathf.Clamp01(animationBlendValue + global::UnityEngine.Time.deltaTime * startSpeedScale);
        }
        else
        {
            animationBlendValue = global::UnityEngine.Mathf.Clamp01(animationBlendValue - global::UnityEngine.Time.deltaTime * endSpeedScale);
        }

        for (int i = 0; i < rodJoints.Length; i++)
        {
            rodJoints[i].rotation = global::UnityEngine.Quaternion.Lerp(
                animatorJoints[i].rotation,
                rigidBodyJoints[i].rotation,
                animationBlendValue);
        }

        bobberJointTransform.position = global::UnityEngine.Vector3.Lerp(
            bobberAnimationTransform.position,
            bobberRigidbodyTransform.position,
            animationBlendValue);
        bobberJointTransform.rotation = global::UnityEngine.Quaternion.Lerp(
            bobberAnimationTransform.rotation,
            bobberRigidbodyTransform.rotation,
            animationBlendValue);

        global::UnityEngine.Vector3 rodTipPos = rodJoints[rodJoints.Length - 1].position;
        fishingLine.SetPosition(0, rodTipPos);

        for (int i = 1; i < fishingLineJoints.Length - 1; i++)
        {
            float curve = fishingLineBeamCurve.Evaluate((float)i / fishingLineJoints.Length);
            global::UnityEngine.Vector3 sagPos = global::UnityEngine.Vector3.Lerp(
                rodTipPos,
                bobberJointTransform.position,
                (float)i / fishingLineJoints.Length) + global::UnityEngine.Vector3.up * (curve * fishingLineBeam);
            global::UnityEngine.Vector3 linePos = global::UnityEngine.Vector3.Lerp(
                fishingLineAnimatorJoints[i].position,
                sagPos,
                animationBlendValue);
            fishingLine.SetPosition(i, linePos);
            fishingLineJoints[i].position = sagPos;
        }

        fishingLine.SetPosition(fishingLineJoints.Length - 1, bobberJointTransform.position);
    }

    // PORTED_RVA: 0x44ae4ac
    private void ResetRigidRod()
    {
        rigidbodyRodTransform.localRotation = global::UnityEngine.Quaternion.identity;
        rigidbodyRodRB.linearVelocity = global::UnityEngine.Vector3.zero;
        rigidbodyRodRB.angularVelocity = global::UnityEngine.Vector3.zero;
    }

    // PORTED_RVA: 0x44ae5a4
    private void ResetRod()
    {
        rodTargetContainer.SetParent(rodParentTransform);
        bobberAnimationRootTransform.SetParent(rodParentTransform);
        bobberJointTransform.SetParent(rodParentTransform);
        fishingLineAnimationRootTransform.SetParent(rodParentTransform);
    }

    // PORTED_RVA: 0x44ae614
    public void StartNibbling()
    {
        global::UnityEngine.Vector3 pos = characterTransform.position + characterTransform.TransformDirection(new global::UnityEngine.Vector3(0f, 0f, startBobberDistance));
        bobberAnimator.SetTrigger("ActionNibbling");
        fishingLineAnimator.SetTrigger("ActionNibbling");
        global::UnityEngine.GameObject sfxPrefab = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Sfx).Get<global::UnityEngine.GameObject>(nibblingSfxId);
        global::UnityEngine.GameObject sfxGo = global::UnityEngine.Object.Instantiate(sfxPrefab);
        nibblingSfxController = sfxGo.GetComponent<global::Assets.Core.Any.SfxInstanceController>();
        nibblingSfxController.SetSelfDestruction(true);
        sfxPrefab.transform.position = rodTarget.position;
        nibblingSfxController.Play(pos, global::UnityEngine.Quaternion.identity, null);
    }

    // PORTED_RVA: 0x44ae850
    public void StopNibbling()
    {
        bobberAnimator.SetTrigger("ActionStopNibbling");
        fishingLineAnimator.SetTrigger("ActionStopNibbling");
    }

    // PORTED_RVA: 0x44ae8d0
    public void MissNibbling()
    {
        if (nibblingSfxController != null)
        {
            nibblingSfxController.Stop(2f);
        }
        bobberAnimator.SetTrigger("ActionMissNibbling");
        fishingLineAnimator.SetTrigger("ActionMissNibbling");
    }

    // PORTED_RVA: 0x44ae98c
    public void StartFishing(global::UnityEngine.Transform transform)
    {
        characterTransform = transform;
        global::UnityEngine.Vector3 pos = transform.position;
        global::UnityEngine.Debug.DrawLine(pos, pos + global::UnityEngine.Vector3.down * 50f, global::UnityEngine.Color.red, 60f);
        rigidbodyRodTransform.gameObject.SetActive(true);
        rodTargetContainer.SetParent(null);
        bobberJointTransform.SetParent(null);
        bobberAnimationRootTransform.SetParent(null);
        fishingLineAnimationRootTransform.SetParent(null);
        bobberAnimator.SetTrigger("ActionFishing");
        fishingRodAnimator.SetTrigger("ActionFishing");
        fishingLineAnimator.SetTrigger("ActionFishing");
        FishingProgress(0f);
    }

    // PORTED_RVA: 0x44aebac
    public void FishingProgress(float progress)
    {
        fishingProgress = progress;
        deltaProgress = lastProgress - progress;
        lastProgress = progress;
        if (progress > lastProgress - deltaProgress)
        {
            fishingLineBeam = global::UnityEngine.Mathf.Max(0f, fishingLineBeam + deltaProgress * 8f);
        }
        else
        {
            fishingLineBeam = global::UnityEngine.Mathf.Min(1f, fishingLineBeam + deltaProgress * 5f);
        }

        bobberAnimator.SetFloat("FishingProgress", progress);
        fishingLineAnimator.SetFloat("FishingProgress", progress);

        global::UnityEngine.Vector3 start = characterTransform.position + (characterTransform.rotation * global::UnityEngine.Vector3.forward) * startBobberDistance;
        global::UnityEngine.Vector3 end = characterTransform.position + (characterTransform.rotation * global::UnityEngine.Vector3.forward) * endBobberDistance;
        rodTargetContainer.position = global::UnityEngine.Vector3.Lerp(start, end, fishingProgress);
    }

    // PORTED_RVA: 0x44aee44
    public void StartMiniGame()
    {
        if (nibblingSfxController != null)
        {
            nibblingSfxController.Stop(2f);
        }
        isMiniGame = true;
        targetAnimator.SetTrigger("ActionFishingMiniGame");
        bobberAnimator.SetTrigger("ActionFishingMiniGame");
        fishingLineAnimator.SetTrigger("ActionFishingMiniGame");
        global::UnityEngine.GameObject sfxPrefab = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Sfx).Get<global::UnityEngine.GameObject>(progressSfxId);
        global::UnityEngine.GameObject sfxGo = global::UnityEngine.Object.Instantiate(sfxPrefab, rodTarget);
        progressSfxContoller = sfxGo.GetComponent<global::Assets.Core.Any.SfxInstanceController>();
        progressSfxContoller.SetSelfDestruction(true);
        progressSfxContoller.Play();
        isMinigame = true;
    }

    // PORTED_RVA: 0x44af014
    public void EndFishing(bool success, string fishId)
    {
        if (progressSfxContoller != null)
        {
            progressSfxContoller.Stop(2f);
        }
        if (nibblingSfxController != null)
        {
            nibblingSfxController.Stop(2f);
        }
        if (success)
        {
            controller = _manager.CacheManager.Take<global::Assets.Core.GameCache.FishingRodFishPoolItemController>(global::Assets.Core.Manager.CacheType.Object, fishId);
            controller.Init();
            controller.transform.SetParent(bobberJointTransform);
            controller.transform.localRotation = global::UnityEngine.Quaternion.Euler(-90f, 0f, 0f);
            if (isMinigame)
            {
                fishingRodAnimator.SetTrigger("ActionFishingEnd");
                bobberAnimator.SetTrigger("ActionFishingEnd");
                fishingLineAnimator.SetTrigger("ActionFishingEnd");
            }
            controller.fishAnimator.SetTrigger("Flapping");
        }
        isMiniGame = false;
    }

    // PORTED_RVA: 0x44af23c
    private void OnDisable()
    {
        animationBlendValue = 0f;
        rigidbodyRodTransform.gameObject.SetActive(false);
        ResetRod();
        ResetRigidRod();
        if (controller != null)
        {
            controller.Dispose();
            controller = null;
        }
        characterTransform = null;
        progressSfxContoller = null;
    }

    // PORTED_RVA: 0x44af320
    private void OnDrawGizmos()
    {
        if (rigidbodyRodRB != null)
        {
            global::UnityEngine.Gizmos.color = global::UnityEngine.Color.blue;
            global::UnityEngine.Gizmos.DrawWireCube(rigidbodyRodTransform.position + rigidbodyRodTransform.TransformDirection(rodStart), global::UnityEngine.Vector3.one * 0.2f);
            global::UnityEngine.Gizmos.color = global::UnityEngine.Color.green;
            global::UnityEngine.Gizmos.DrawWireCube(rigidbodyRodTransform.position + rigidbodyRodTransform.TransformDirection(rodCenter), global::UnityEngine.Vector3.one * 0.5f);
            global::UnityEngine.Gizmos.color = global::UnityEngine.Color.blue;
            global::UnityEngine.Gizmos.DrawWireCube(rigidbodyRodTransform.position + rigidbodyRodTransform.TransformDirection(rodEnd), global::UnityEngine.Vector3.one * 0.2f);
        }

        if (rodTarget != null)
        {
            rigidbodyRodTransform.TransformDirection(rodEnd);
            _ = rodTarget.position;
            rigidbodyRodTransform.TransformDirection(rodEnd);
        }
    }
}
