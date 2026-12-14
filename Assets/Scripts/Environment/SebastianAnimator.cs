using UnityEngine;

// Anima los huesos de Sebastian segun el estado actual y actualiza el shader y la niebla
public sealed class SebastianAnimator : MonoBehaviour
{
    public enum PoseMode
    {
        Idle,
        Patrol,
        Investigate,
        Chase,
        Attack,
        Ending
    }

    [Header("Referencias")]
    public Transform lookTarget;
    public SkinnedMeshRenderer meshRenderer;
    public ParticleSystem mistParticles;

    public PoseMode Mode { get; private set; } = PoseMode.Idle;
    public float MoveSpeed { get; set; }
    public float DissolveAmount { get; set; }

    private Transform hips, spine, chest, neck, head;
    private Transform shoulderL, upperArmL, lowerArmL, handL, fingersL;
    private Transform shoulderR, upperArmR, lowerArmR, handR, fingersR;
    private Transform upperLegL, lowerLegL, footL;
    private Transform upperLegR, lowerLegR, footR;
    private Transform gownFront, gownBack, gownLeft, gownRight;

    private Vector3 hipsBasePos;
    private float leftSign = -1f;
    private bool rigReady;

    private float walkPhase;
    private float aggroBlend;
    private float modeTime;
    private float twitchTimer = 2.5f;
    private float twitchDuration;
    private float twitchRoll;
    private float twitchYaw;
    private float endingReveal;
    private float lastSentAggro = -1f;
    private float lastSentDissolve = -1f;

    private MaterialPropertyBlock mpb;
    private static readonly int AggroId = Shader.PropertyToID("_Aggro");
    private static readonly int DissolveId = Shader.PropertyToID("_Dissolve");

    private void Awake()
    {
        mpb = new MaterialPropertyBlock();
        CacheRig();
    }

    public void SetMode(PoseMode mode)
    {
        if (Mode == mode) return;
        Mode = mode;
        modeTime = 0f;
        if (mode == PoseMode.Ending) endingReveal = 0f;
    }

    private void CacheRig()
    {
        if (meshRenderer == null) meshRenderer = GetComponentInChildren<SkinnedMeshRenderer>(true);

        hips = FindBone("Hips");
        spine = FindBone("Spine");
        chest = FindBone("Chest");
        neck = FindBone("Neck");
        head = FindBone("Head");

        shoulderL = FindBone("Shoulder.L");
        upperArmL = FindBone("UpperArm.L");
        lowerArmL = FindBone("LowerArm.L");
        handL = FindBone("Hand.L");
        fingersL = FindBone("Fingers.L");

        shoulderR = FindBone("Shoulder.R");
        upperArmR = FindBone("UpperArm.R");
        lowerArmR = FindBone("LowerArm.R");
        handR = FindBone("Hand.R");
        fingersR = FindBone("Fingers.R");

        upperLegL = FindBone("UpperLeg.L");
        lowerLegL = FindBone("LowerLeg.L");
        footL = FindBone("Foot.L");

        upperLegR = FindBone("UpperLeg.R");
        lowerLegR = FindBone("LowerLeg.R");
        footR = FindBone("Foot.R");

        gownFront = FindBone("GownFront");
        gownBack = FindBone("GownBack");
        gownLeft = FindBone("GownLeft");
        gownRight = FindBone("GownRight");

        if (hips != null)
        {
            hipsBasePos = hips.localPosition;
            rigReady = true;
        }
        if (upperArmL != null && upperArmR != null)
        {
            // Mira hacia que lado quedo X tras importar el DAE para girar los brazos bien
            Vector3 lLocal = transform.InverseTransformPoint(upperArmL.position);
            leftSign = lLocal.x < 0f ? -1f : 1f;
        }
    }

    private Transform FindBone(string boneName)
    {
        string alt = boneName.Replace('.', '_');
        var all = GetComponentsInChildren<Transform>(true);
        for (int i = 0; i < all.Length; i++)
        {
            string n = all[i].name;
            if (n == boneName || n == alt) return all[i];
        }
        return null;
    }

    private void LateUpdate() => StepAnimation(Time.deltaTime, Time.time);

    public void StepAnimation(float dt, float t)
    {
        if (!rigReady) CacheRig();
        if (!rigReady) return;
        if (dt <= 0f) dt = 1f / 60f;

        modeTime += dt;

        float strideRate = Mode switch
        {
            PoseMode.Chase => 8.8f,
            PoseMode.Investigate => 5.0f,
            PoseMode.Patrol => 3.6f,
            _ => 1.6f
        };
        walkPhase += dt * strideRate * (MoveSpeed > 0.1f ? Mathf.Clamp(MoveSpeed * 0.55f, 0.7f, 1.8f) : 0.45f);

        UpdateHeadTwitch(dt);

        float targetAggro = Mode switch
        {
            PoseMode.Chase or PoseMode.Attack => 1.0f,
            PoseMode.Investigate => 0.35f,
            _ => 0.0f
        };
        aggroBlend = Mathf.MoveTowards(aggroBlend, targetAggro, dt * 3.2f);

        ApplyPose(t, dt);
        UpdateShaderAndParticles();
    }

    // Tics bruscos de cabeza al patrullar o perseguir
    private void UpdateHeadTwitch(float dt)
    {
        if (Mode == PoseMode.Ending)
        {
            twitchDuration = 0f;
            twitchRoll = Mathf.Lerp(twitchRoll, 0f, dt * 6f);
            twitchYaw = Mathf.Lerp(twitchYaw, 0f, dt * 6f);
            return;
        }

        if (twitchDuration > 0f)
        {
            twitchDuration -= dt;
            if (twitchDuration <= 0f)
                twitchTimer = Mode == PoseMode.Chase ? Random.Range(0.45f, 1.3f) : Random.Range(2.4f, 5.2f);
        }
        else
        {
            twitchTimer -= dt;
            if (twitchTimer <= 0f)
            {
                twitchDuration = Mode == PoseMode.Chase ? Random.Range(0.14f, 0.32f) : Random.Range(0.35f, 0.85f);
                float side = Random.value < 0.5f ? -1f : 1f;
                twitchRoll = side * Random.Range(20f, 36f);
                twitchYaw = side * Random.Range(6f, 16f);
            }
        }
    }

    private void ApplyPose(float t, float dt)
    {
        float blend = Mathf.Clamp01(dt * (Mode == PoseMode.Attack ? 18f : 10f));
        float s = Mathf.Sin(walkPhase);
        float c = Mathf.Cos(walkPhase);
        float breath = Mathf.Sin(t * 2.1f);
        float sob = Mathf.Sin(t * 4.4f);

        float floatY = 0.03f + breath * 0.025f;
        float hipsPitch = 4f, hipsYaw = 0f, hipsRoll = breath * 1.5f;
        float spinePitch = 8f + sob * 1.6f;
        float chestPitch = 10f + sob * 2.2f, chestYaw = 0f;
        float neckPitch = 8f, headPitch = 14f + sob * 2.5f, headYaw = 0f, headRoll = 4f;

        float armDown = 36f;
        float lArmPitch = -8f, lArmOut = 0f, lElbow = -16f, lHandPitch = -8f, lFingerCurl = 18f;
        float rArmPitch = -8f, rArmOut = 0f, rElbow = -16f, rHandPitch = -8f, rFingerCurl = 18f;

        float lThigh = -4f, lKnee = 10f, lFoot = 8f;
        float rThigh = -4f, rKnee = 10f, rFoot = 8f;
        float gFront = -4f, gBack = 6f, gLeft = 2f, gRight = -2f;

        switch (Mode)
        {
            case PoseMode.Patrol:
                floatY = 0.06f + Mathf.Abs(s) * 0.035f + breath * 0.02f;
                hipsPitch = 6f; hipsYaw = s * 5f; hipsRoll = c * 2.5f;
                spinePitch = 7f; chestPitch = 8f; chestYaw = -s * 6f;
                neckPitch = 5f; headPitch = 10f + breath * 2f;
                headRoll = twitchDuration > 0f ? twitchRoll : Mathf.Sin(t * 0.9f) * 7f;
                headYaw = twitchDuration > 0f ? twitchYaw : Mathf.Sin(t * 0.65f) * 10f;

                lArmPitch = -6f - s * 14f; rArmPitch = -6f + s * 14f;
                lArmOut = 3f; rArmOut = 3f;
                lElbow = -18f - Mathf.Max(0f, -s) * 10f; rElbow = -18f - Mathf.Max(0f, s) * 10f;
                lFingerCurl = 24f; rFingerCurl = 24f;

                lThigh = -s * 17f - 4f; rThigh = s * 17f - 4f;
                lKnee = 14f + Mathf.Max(0f, s) * 18f; rKnee = 14f + Mathf.Max(0f, -s) * 18f;
                lFoot = 14f; rFoot = 14f;

                gFront = -5f + Mathf.Abs(s) * 6f; gBack = 12f + Mathf.Abs(s) * 8f;
                gLeft = 4f + c * 5f; gRight = -4f + c * 5f;
                break;

            case PoseMode.Investigate:
                floatY = 0.05f + breath * 0.02f;
                hipsPitch = 5f; spinePitch = 6f; chestPitch = 11f;
                neckPitch = 4f; headPitch = 4f;
                headRoll = 28f + Mathf.Sin(t * 11f) * 2.2f;
                headYaw = Mathf.Sin(t * 1.4f) * 14f;

                lArmPitch = -16f - s * 12f; lElbow = -24f;
                rArmPitch = -64f + Mathf.Sin(t * 3.5f) * 6f;
                rArmOut = 8f; rElbow = -24f; rFingerCurl = 38f;

                lThigh = -s * 20f - 5f; rThigh = s * 20f - 5f;
                lKnee = 16f + Mathf.Max(0f, s) * 20f; rKnee = 16f + Mathf.Max(0f, -s) * 20f;
                lFoot = 16f; rFoot = 16f;

                gFront = -4f; gBack = 16f + Mathf.Abs(s) * 6f;
                gLeft = 5f + c * 4f; gRight = -5f + c * 4f;
                break;

            case PoseMode.Chase:
                float jitter = Mathf.Sin(t * 29f) * 4.5f;
                floatY = 0.11f + Mathf.Abs(s) * 0.05f;
                hipsPitch = 14f; hipsYaw = s * 9f; hipsRoll = c * 5f;
                spinePitch = 12f; chestPitch = 16f; chestYaw = -s * 11f;

                neckPitch = -14f; headPitch = -18f + jitter * 0.4f;
                headRoll = (twitchDuration > 0f ? twitchRoll : 12f * Mathf.Sin(t * 3.7f)) + jitter;
                headYaw = (twitchDuration > 0f ? twitchYaw : 0f) + Mathf.Cos(t * 23f) * 3.5f;

                // Brazos hacia adelante intentando agarrar al jugador
                lArmPitch = -92f + s * 11f; rArmPitch = -98f - s * 11f;
                lArmOut = 10f; rArmOut = 10f;
                lElbow = -22f - Mathf.Sin(t * 7f) * 8f; rElbow = -18f + Mathf.Sin(t * 7f) * 8f;
                lHandPitch = -14f; rHandPitch = -14f;
                lFingerCurl = 58f + Mathf.Sin(t * 12f) * 10f; rFingerCurl = 58f - Mathf.Sin(t * 12f) * 10f;

                lThigh = -s * 30f + 6f; rThigh = s * 30f + 6f;
                lKnee = 26f + Mathf.Max(0f, s) * 26f; rKnee = 26f + Mathf.Max(0f, -s) * 26f;
                lFoot = 24f; rFoot = 24f;

                gFront = 10f + Mathf.Abs(s) * 6f; gBack = 28f + Mathf.Sin(t * 13f) * 7f;
                gLeft = 10f + c * 9f; gRight = -10f + c * 9f;
                break;

            case PoseMode.Attack:
                float spasm = Mathf.Sin(t * 42f);
                float lunge = Mathf.Clamp01(modeTime / 0.25f);
                floatY = 0.14f + spasm * 0.015f;
                hipsPitch = 10f; spinePitch = 10f; chestPitch = 12f;
                neckPitch = -12f; headPitch = -16f + spasm * 6f;
                headRoll = 26f + spasm * 14f; headYaw = Mathf.Cos(t * 36f) * 12f;

                lArmPitch = Mathf.Lerp(-82f, -116f, lunge); rArmPitch = Mathf.Lerp(-82f, -116f, lunge);
                lArmOut = Mathf.Lerp(28f, 6f, lunge); rArmOut = Mathf.Lerp(28f, 6f, lunge);
                lElbow = -22f + spasm * 8f; rElbow = -22f - spasm * 8f;
                lFingerCurl = 62f; rFingerCurl = 62f;

                lThigh = 8f; rThigh = 8f; lKnee = 30f; rKnee = 30f; lFoot = 25f; rFoot = 25f;
                gFront = 8f; gBack = 26f + spasm * 5f; gLeft = 12f; gRight = -12f;
                break;

            case PoseMode.Ending:
                endingReveal = Mathf.Clamp01(endingReveal + dt * 0.75f);
                floatY = 0.02f + breath * 0.012f;
                hipsPitch = 2f; spinePitch = 4f; chestPitch = 4f;
                neckPitch = Mathf.Lerp(10f, -2f, endingReveal);
                headPitch = Mathf.Lerp(18f, -5f, endingReveal);
                headRoll = Mathf.Lerp(6f, 2f, endingReveal);
                lArmPitch = -5f; rArmPitch = -5f; lElbow = -10f; rElbow = -10f;
                lFingerCurl = 14f; rFingerCurl = 14f;
                lThigh = 0f; rThigh = 0f; lKnee = 4f; rKnee = 4f; lFoot = 0f; rFoot = 0f;
                gFront = -3f; gBack = 5f; gLeft = 2f; gRight = -2f;
                break;
        }

        // Gira un poco la cabeza para seguir al jugador
        if (lookTarget != null && head != null &&
            (Mode == PoseMode.Chase || Mode == PoseMode.Investigate || Mode == PoseMode.Ending || Mode == PoseMode.Attack))
        {
            Vector3 toTarget = transform.InverseTransformPoint(lookTarget.position) - new Vector3(0f, 1.12f, 0.04f);
            if (toTarget.z > 0.1f)
            {
                float aimYaw = Mathf.Clamp(Mathf.Atan2(toTarget.x, toTarget.z) * Mathf.Rad2Deg, -42f, 42f);
                float aimPitch = Mathf.Clamp(-Mathf.Atan2(toTarget.y, Mathf.Max(0.2f, toTarget.z)) * Mathf.Rad2Deg, -28f, 22f);
                headYaw = Mathf.Lerp(headYaw, aimYaw, 0.65f);
                headPitch = Mathf.Lerp(headPitch, aimPitch, 0.45f);
            }
        }

        hips.localPosition = Vector3.Lerp(hips.localPosition, hipsBasePos + new Vector3(0f, floatY, 0f), blend);

        SetRot(hips, Quaternion.Euler(hipsPitch, hipsYaw, hipsRoll), blend);
        SetRot(spine, Quaternion.Euler(spinePitch, 0f, 0f), blend);
        SetRot(chest, Quaternion.Euler(chestPitch, chestYaw, 0f), blend);
        SetRot(neck, Quaternion.Euler(neckPitch, headYaw * 0.35f, headRoll * 0.25f), blend);
        SetRot(head, Quaternion.Euler(headPitch, headYaw * 0.65f, headRoll * 0.75f), blend);

        // Primero cerramos la A-pose en Z y luego elevamos en X
        float lZ = -leftSign * (armDown - lArmOut);
        float rZ = leftSign * (armDown - rArmOut);
        SetRot(shoulderL, Quaternion.Euler(Mode == PoseMode.Chase ? -10f : 2f, 0f, -leftSign * 4f), blend);
        SetRot(shoulderR, Quaternion.Euler(Mode == PoseMode.Chase ? -10f : 2f, 0f, leftSign * 4f), blend);
        SetRot(upperArmL, Quaternion.Euler(lArmPitch, 0f, 0f) * Quaternion.Euler(0f, 0f, lZ), blend);
        SetRot(upperArmR, Quaternion.Euler(rArmPitch, 0f, 0f) * Quaternion.Euler(0f, 0f, rZ), blend);
        SetRot(lowerArmL, Quaternion.Euler(lElbow, 0f, 0f), blend);
        SetRot(lowerArmR, Quaternion.Euler(rElbow, 0f, 0f), blend);
        SetRot(handL, Quaternion.Euler(lHandPitch, 0f, 0f), blend);
        SetRot(handR, Quaternion.Euler(rHandPitch, 0f, 0f), blend);
        SetRot(fingersL, Quaternion.Euler(-lFingerCurl, 0f, 0f), blend);
        SetRot(fingersR, Quaternion.Euler(-rFingerCurl, 0f, 0f), blend);

        SetRot(upperLegL, Quaternion.Euler(lThigh, 0f, 0f), blend);
        SetRot(upperLegR, Quaternion.Euler(rThigh, 0f, 0f), blend);
        SetRot(lowerLegL, Quaternion.Euler(lKnee, 0f, 0f), blend);
        SetRot(lowerLegR, Quaternion.Euler(rKnee, 0f, 0f), blend);
        SetRot(footL, Quaternion.Euler(lFoot, 0f, 0f), blend);
        SetRot(footR, Quaternion.Euler(rFoot, 0f, 0f), blend);

        SetRot(gownFront, Quaternion.Euler(gFront, 0f, 0f), blend);
        SetRot(gownBack, Quaternion.Euler(gBack, 0f, 0f), blend);
        SetRot(gownLeft, Quaternion.Euler(0f, 0f, -leftSign * gLeft), blend);
        SetRot(gownRight, Quaternion.Euler(0f, 0f, -leftSign * gRight), blend);
    }

    private static void SetRot(Transform bone, Quaternion target, float blend)
    {
        if (bone != null) bone.localRotation = Quaternion.Slerp(bone.localRotation, target, blend);
    }

    private void UpdateShaderAndParticles()
    {
        float d = Mathf.Clamp01(DissolveAmount);
        if (meshRenderer != null && (Mathf.Abs(aggroBlend - lastSentAggro) > 0.005f || Mathf.Abs(d - lastSentDissolve) > 0.005f))
        {
            lastSentAggro = aggroBlend;
            lastSentDissolve = d;
            meshRenderer.GetPropertyBlock(mpb);
            mpb.SetFloat(AggroId, aggroBlend);
            mpb.SetFloat(DissolveId, d);
            meshRenderer.SetPropertyBlock(mpb);
        }

        if (mistParticles != null)
        {
            var emission = mistParticles.emission;
            emission.rateOverTime = d > 0.85f ? 0f : Mathf.Lerp(9f, 28f, aggroBlend);
        }
    }
}
