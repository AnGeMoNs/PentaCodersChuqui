using UnityEngine;

// IA del fantasma de Sebastian, su velocidad, presencia y dano suben a medida que subimos de piso
public sealed class SebastianGhost : MonoBehaviour
{
    public enum State
    {
        Dormant,
        Manifesting,
        Patrol,
        Investigate,
        Chase,
        StrikeRecoil,
        FadingOut,
        Attacking,
        Disabled
    }

    private readonly struct FloorProfile
    {
        public readonly bool active;
        public readonly float initialDelay;
        public readonly float activeDuration;
        public readonly float restDuration;
        public readonly float patrolSpeed;
        public readonly float investigateSpeed;
        public readonly float chaseSpeed;
        public readonly float sightRange;
        public readonly float crouchSight;
        public readonly float runNoiseRange;
        public readonly float damage;
        public readonly float strikeCooldown;
        public readonly string arrivalHint;

        public FloorProfile(bool active, float initialDelay, float activeDuration, float restDuration,
            float patrolSpeed, float investigateSpeed, float chaseSpeed,
            float sightRange, float crouchSight, float runNoiseRange,
            float damage, float strikeCooldown, string arrivalHint)
        {
            this.active = active;
            this.initialDelay = initialDelay;
            this.activeDuration = activeDuration;
            this.restDuration = restDuration;
            this.patrolSpeed = patrolSpeed;
            this.investigateSpeed = investigateSpeed;
            this.chaseSpeed = chaseSpeed;
            this.sightRange = sightRange;
            this.crouchSight = crouchSight;
            this.runNoiseRange = runNoiseRange;
            this.damage = damage;
            this.strikeCooldown = strikeCooldown;
            this.arrivalHint = arrivalHint;
        }
    }

    // Configuracion de agresividad por piso (0 = piso 1 hasta 4 = piso 5 morgue)
    private static readonly FloorProfile[] Profiles =
    {
        new FloorProfile(false, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, 0f, null),
        new FloorProfile(true, 11f, 22f, 14f, 1.65f, 2.25f, 2.85f, 9.5f, 4.5f, 11f, 25f, 6.5f,
            "Un llanto infantil resuena a lo lejos... Sebastián ronda esta planta."),
        new FloorProfile(true, 6.5f, 32f, 9f, 1.95f, 2.65f, 3.30f, 11.5f, 5.5f, 13.5f, 35f, 5.5f,
            "Sebastián está más inquieto en Pediatría. Evita correr frente a él."),
        new FloorProfile(true, 4.2f, 46f, 5.5f, 2.25f, 3.05f, 3.75f, 13.5f, 6.5f, 16f, 50f, 4.5f,
            "La presencia de Sebastián es intensa aquí. Sus ataques son mucho más letales."),
        new FloorProfile(true, 2.8f, 999f, 3.5f, 2.45f, 3.35f, 4.10f, 15.0f, 7.2f, 18f, 70f, 4.0f,
            "Sebastián no te dejará avanzar fácilmente. Llega hasta la cámara mortuoria.")
    };

    [Header("Referencias")]
    public Transform player;
    public PlayerMovement playerMovement;
    public NightVisionController nightVision;
    public Transform visualRoot;
    public SebastianAnimator animator;
    public Light auraLight;
    public AudioSource voiceSource;
    public AudioSource crySource;
    public AudioSource heartbeatSource;

    [Header("Sonidos")]
    public AudioClip sobClip;
    public AudioClip cryLoopClip;
    public AudioClip whisperClip;
    public AudioClip threatStingClip;
    public AudioClip heartbeatClip;

    [Header("Parámetros base")]
    [SerializeField] private float catchDistance = 1.15f;
    [SerializeField] private float nightVisionSightBonus = 2.4f;

    public State CurrentState { get; private set; } = State.Dormant;
    public float FearIntensity { get; private set; }

    private int currentFloor = -1;
    private int patrolIndex;
    private float stateTimer;
    private float activeTimer;
    private float lostSightTimer;
    private float voiceCooldown;
    private float lightCheckTimer;
    private float lastStingTime = -10f;
    private float dissolve = 1f;
    private float currentMoveSpeed;
    private float nextRestDelay;
    private Vector3 investigateTarget;
    private Vector3 lastKnownPlayerPos;
    private bool visualVisible;
    private HidingLocker compromisedLocker;
    private readonly bool[] floorAnnounced = new bool[5];

    private GameManager game;
    private UIManager ui;
    private AudioManager audioMgr;
    private Transform mainCamTransform;
    private FlickeringLight[] hospitalLights;

    private static readonly Color PatrolAura = new Color(0.54f, 0.68f, 0.64f);
    private static readonly Color ChaseAura = new Color(0.76f, 0.84f, 0.80f);

    // Puntos de patrulla por cada piso para moverse sin NavMesh
    private static readonly Vector3[][] FloorWaypoints =
    {
        new[] { new Vector3(16f, 0f, 0f) },
        new[]
        {
            new Vector3(-2f, 4f, 0f), new Vector3(0f, 4f, 1.2f), new Vector3(4f, 4f, 0f),
            new Vector3(8f, 4f, 0f), new Vector3(12f, 4f, 0f), new Vector3(16f, 4f, 0f),
            new Vector3(20f, 4f, 0f), new Vector3(24f, 4f, 0f)
        },
        new[]
        {
            new Vector3(-2f, 8f, 0f), new Vector3(4f, 8f, 0f), new Vector3(8f, 8f, 0f),
            new Vector3(12f, 8f, 0f), new Vector3(17f, 8f, 0f), new Vector3(8f, 8f, 4.5f),
            new Vector3(8f, 8f, 8.8f), new Vector3(14f, 8f, 8.8f), new Vector3(20f, 8f, 8.8f),
            new Vector3(26.5f, 8f, 8.8f), new Vector3(26.5f, 8f, 13f), new Vector3(26.5f, 8f, 17.2f),
            new Vector3(22.5f, 8f, 17.2f), new Vector3(19.5f, 8f, 17.2f)
        },
        new[]
        {
            new Vector3(26.5f, 12f, 16f), new Vector3(22.5f, 12f, 16f), new Vector3(18.5f, 12f, 16f),
            new Vector3(14.5f, 12f, 16f), new Vector3(10.5f, 12f, 16f), new Vector3(7.0f, 12f, 16f),
            new Vector3(7.0f, 12f, 14.5f)
        },
        new[]
        {
            new Vector3(7.0f, 16f, 16f), new Vector3(11.0f, 16f, 16f), new Vector3(15.0f, 16f, 16f),
            new Vector3(19.0f, 16f, 16f), new Vector3(23.0f, 16f, 16f), new Vector3(25.2f, 16f, 17.6f),
            new Vector3(25.2f, 16f, 14.4f)
        }
    };

    private FloorProfile ActiveProfile => Profiles[Mathf.Clamp(currentFloor, 0, Profiles.Length - 1)];

    private void Start()
    {
        game = GameManager.Instance;
        ui = UIManager.Instance;
        audioMgr = AudioManager.Instance;
        if (Camera.main != null) mainCamTransform = Camera.main.transform;
        hospitalLights = FindObjectsByType<FlickeringLight>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        if (animator == null) animator = GetComponentInChildren<SebastianAnimator>(true);
        if (animator != null && mainCamTransform != null)
            animator.lookTarget = mainCamTransform;

        dissolve = 1f;
        SetVisualVisible(false);

        if (heartbeatSource != null && heartbeatClip != null)
        {
            heartbeatSource.clip = heartbeatClip;
            heartbeatSource.loop = true;
            heartbeatSource.volume = 0f;
            heartbeatSource.Play();
        }
        if (crySource != null && cryLoopClip != null)
        {
            crySource.clip = cryLoopClip;
            crySource.loop = true;
            crySource.volume = 0f;
            crySource.Play();
        }
        voiceCooldown = Random.Range(3f, 6f);
    }

    private void Update()
    {
        if (CurrentState == State.Disabled || player == null) return;

        if (CurrentState == State.Attacking)
        {
            FearIntensity = 1f;
            dissolve = Mathf.MoveTowards(dissolve, 0f, Time.deltaTime * 4f);
            if (animator != null)
            {
                animator.DissolveAmount = dissolve;
                animator.MoveSpeed = 0f;
            }
            UpdateLighting();
            return;
        }

        // Si el jugador esta en pausa, leyendo una nota o usando un teclado, el fantasma espera
        if ((game != null && (game.IsPaused || game.IsEnded)) ||
            (ui != null && (ui.IsDocumentOpen || ui.IsKeypadOpen)))
        {
            FearIntensity = 0f;
            SetHeartbeat(0f, 1f);
            SetCryVolume(0f, 10f);
            return;
        }

        int playerFloor = GetFloor(player.position.y);
        FloorProfile floorProf = Profiles[playerFloor];

        // En el piso 1 queda apagado para dejar explorar con calma
        if (!floorProf.active)
        {
            FearIntensity = 0f;
            if (CurrentState != State.Dormant)
            {
                currentFloor = playerFloor;
                CurrentState = State.Dormant;
                dissolve = 1f;
                SetVisualVisible(false);
            }
            SetHeartbeat(0f, 1f);
            SetCryVolume(0f, 8f);
            return;
        }

        if (playerFloor != currentFloor || CurrentState == State.Dormant)
        {
            FearIntensity = 0f;
            BeginManifesting(playerFloor, floorProf.initialDelay);
            return;
        }

        if (CurrentState == State.Manifesting)
        {
            FearIntensity = 0f;
            SetHeartbeat(0f, 1f);
            SetCryVolume(0f, 8f);
            stateTimer -= Time.deltaTime;
            if (stateTimer <= 0f) SpawnOnCurrentFloor();
            return;
        }

        if (CurrentState == State.StrikeRecoil)
        {
            stateTimer -= Time.deltaTime;
            SetCryVolume(0f, 12f);
            UpdateAnimator();
            UpdateLighting();
            if (stateTimer <= 0f)
            {
                nextRestDelay = ActiveProfile.strikeCooldown;
                CurrentState = State.FadingOut;
            }
            return;
        }

        if (CurrentState == State.FadingOut)
        {
            dissolve = Mathf.MoveTowards(dissolve, 1f, Time.deltaTime * 1.1f);
            SetHeartbeat(0f, 4f);
            SetCryVolume(0f, 4f);
            UpdateAnimator();
            UpdateLighting();
            if (dissolve >= 0.99f)
                BeginManifesting(currentFloor, nextRestDelay > 0f ? nextRestDelay : ActiveProfile.restDuration);
            return;
        }

        dissolve = Mathf.MoveTowards(dissolve, 0f, Time.deltaTime * 1.15f);
        currentMoveSpeed = 0f;
        UpdateBehavior();
        UpdateAnimator();
        UpdateLighting();
        DisturbNearbyLights();
        UpdateAudio();
    }

    // Hace parpadear con chispas las lamparas cercanas al fantasma para avisar su presencia
    private void DisturbNearbyLights()
    {
        if (hospitalLights == null) return;
        lightCheckTimer -= Time.deltaTime;
        if (lightCheckTimer > 0f) return;
        lightCheckTimer = 0.55f;

        Vector3 myPos = transform.position;
        for (int i = 0; i < hospitalLights.Length; i++)
        {
            var lamp = hospitalLights[i];
            if (lamp == null || !lamp.gameObject.activeInHierarchy) continue;
            if (Mathf.Abs(lamp.transform.position.y - myPos.y) > 3.6f) continue;
            if (SqrHorizontalDistance(lamp.transform.position, myPos) < 25f)
                lamp.TriggerIntenseFlicker(1.1f);
        }
    }

    public void EnterAttackState()
    {
        CurrentState = State.Attacking;
        SetVisualVisible(true);
        dissolve = 0f;
        SetHeartbeat(0f, 1f);
        if (crySource != null) crySource.volume = 0f;

        if (player != null)
        {
            Vector3 toPlayer = player.position - transform.position;
            toPlayer.y = 0f;
            if (toPlayer.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(toPlayer.normalized, Vector3.up);
        }

        if (animator != null)
        {
            if (mainCamTransform != null) animator.lookTarget = mainCamTransform;
            animator.DissolveAmount = 0f;
            animator.SetMode(SebastianAnimator.PoseMode.Attack);
        }
    }

    public void DisableGhost()
    {
        CurrentState = State.Disabled;
        FearIntensity = 0f;
        compromisedLocker = null;
        SetVisualVisible(false);
        SetHeartbeat(0f, 1f);
        if (crySource != null) crySource.volume = 0f;
        if (voiceSource != null && voiceSource.isPlaying) voiceSource.Stop();
    }

    // Revisa si Sebastian estaba mirando cuando el jugador se metio al casillero
    public bool OnPlayerEnteredLocker(HidingLocker locker)
    {
        compromisedLocker = null;
        if (locker == null || player == null) return false;
        if (CurrentState != State.Patrol && CurrentState != State.Investigate && CurrentState != State.Chase)
            return false;
        if (GetFloor(player.position.y) != currentFloor) return false;

        float dist = HorizontalDistance(transform.position, player.position);
        bool directSight = CanSeePlayerUnchecked(dist, ActiveProfile);
        if ((CurrentState == State.Chase && lostSightTimer < 1.25f && dist < 10.5f) || (directSight && dist < 8.5f))
        {
            compromisedLocker = locker;
            EnterChase();
            return true;
        }
        return false;
    }

    private void BeginManifesting(int floor, float delay)
    {
        currentFloor = floor;
        CurrentState = State.Manifesting;
        stateTimer = delay;
        dissolve = 1f;
        SetVisualVisible(false);
    }

    // Aparece en el punto mas alejado del jugador dentro del mismo piso
    private void SpawnOnCurrentFloor()
    {
        var points = FloorWaypoints[currentFloor];
        int bestIndex = 0;
        float bestSqr = -1f;
        Vector3 pPos = player.position;
        for (int i = 0; i < points.Length; i++)
        {
            float d = SqrHorizontalDistance(points[i], pPos);
            if (d > bestSqr)
            {
                bestSqr = d;
                bestIndex = i;
            }
        }

        transform.position = points[bestIndex];
        patrolIndex = (bestIndex + 1) % points.Length;
        CurrentState = State.Patrol;
        stateTimer = 1.2f;
        activeTimer = ActiveProfile.activeDuration;
        nextRestDelay = ActiveProfile.restDuration;
        dissolve = 1f;
        SetVisualVisible(true);

        if (animator != null)
        {
            animator.DissolveAmount = 1f;
            animator.SetMode(SebastianAnimator.PoseMode.Patrol);
        }

        PlayVoice(whisperClip, 0.55f);
        if (!floorAnnounced[currentFloor] && !string.IsNullOrEmpty(ActiveProfile.arrivalHint))
        {
            floorAnnounced[currentFloor] = true;
            ui?.ShowMessage(ActiveProfile.arrivalHint, 4.5f);
        }
    }

    private void UpdateBehavior()
    {
        FloorProfile prof = ActiveProfile;
        float dist = HorizontalDistance(transform.position, player.position);
        bool seesPlayer = CanSeePlayer(dist, prof);

        if (CurrentState == State.Chase)
        {
            if (game != null && game.IsPlayerHiding && compromisedLocker != null && compromisedLocker == game.ActiveLocker)
            {
                Vector3 doorPos = compromisedLocker.exitPoint != null ? compromisedLocker.exitPoint.position : compromisedLocker.transform.position;
                if (SqrHorizontalDistance(transform.position, doorPos) <= 1.56f)
                {
                    var targetLocker = compromisedLocker;
                    compromisedLocker = null;
                    targetLocker.ForceEject();
                    HandleStrike(prof);
                    return;
                }
                MoveViaWaypoints(doorPos, prof.chaseSpeed);
                return;
            }

            if (dist <= catchDistance && (game == null || !game.IsPlayerHiding))
            {
                HandleStrike(prof);
                return;
            }

            if (seesPlayer)
            {
                lastKnownPlayerPos = player.position;
                lostSightTimer = 0f;
                MoveToward(player.position, prof.chaseSpeed);
            }
            else
            {
                lostSightTimer += Time.deltaTime;
                MoveViaWaypoints(lastKnownPlayerPos, prof.chaseSpeed);
                if (lostSightTimer >= 4.0f)
                {
                    CurrentState = State.Investigate;
                    investigateTarget = lastKnownPlayerPos;
                    stateTimer = 5.0f;
                    ui?.ShowMessage("Perdiste de vista a Sebastián...", 2.5f);
                }
            }
            return;
        }

        if (seesPlayer)
        {
            EnterChase();
            return;
        }

        // En pisos bajos o medios se va por un rato si termina su ronda sin ver al jugador
        activeTimer -= Time.deltaTime;
        if (activeTimer <= 0f)
        {
            nextRestDelay = prof.restDuration;
            CurrentState = State.FadingOut;
            return;
        }

        if (playerMovement != null && playerMovement.IsRunning && dist <= prof.runNoiseRange)
        {
            CurrentState = State.Investigate;
            investigateTarget = player.position;
            stateTimer = 6.0f;
        }

        if (CurrentState == State.Investigate)
        {
            if (dist <= catchDistance * 0.9f)
            {
                EnterChase();
                return;
            }

            stateTimer -= Time.deltaTime;
            bool arrived = MoveViaWaypoints(investigateTarget, prof.investigateSpeed);
            if (arrived || stateTimer <= 0f)
            {
                CurrentState = State.Patrol;
                stateTimer = 1.5f;
            }
            return;
        }

        // Patrulla normal entre waypoints del piso
        var points = FloorWaypoints[currentFloor];
        Vector3 target = points[patrolIndex];
        if (SqrHorizontalDistance(transform.position, target) < 0.1225f)
        {
            stateTimer -= Time.deltaTime;
            if (stateTimer <= 0f)
            {
                patrolIndex = (patrolIndex + 1) % points.Length;
                stateTimer = Random.Range(1.0f, 2.2f);
            }
        }
        else
        {
            MoveToward(target, prof.patrolSpeed);
        }
    }

    private void HandleStrike(FloorProfile prof)
    {
        if (crySource != null) crySource.volume = 0f;
        game?.DamagePlayer(prof.damage, transform);

        // Si el jugador sigue vivo, hace el gesto de ataque y se retira unos segundos
        if (game == null || !game.IsEnded)
        {
            CurrentState = State.StrikeRecoil;
            stateTimer = 0.55f;
            if (animator != null) animator.SetMode(SebastianAnimator.PoseMode.Attack);
        }
    }

    private void EnterChase()
    {
        CurrentState = State.Chase;
        lostSightTimer = 0f;
        lastKnownPlayerPos = player.position;
        if (crySource != null) crySource.volume = 0f;
        game?.RegisterSpotted();

        if (Time.time - lastStingTime > 6f)
        {
            lastStingTime = Time.time;
            if (threatStingClip != null && audioMgr != null) audioMgr.PlaySFX(threatStingClip, 0.72f);
            ui?.ShowMessage("¡Sebastián te ha visto! Corre o escóndete en un casillero.", 3f);
        }
    }

    private bool CanSeePlayer(float dist, FloorProfile prof)
    {
        if (game != null && game.IsPlayerHiding)
            return compromisedLocker != null && compromisedLocker == game.ActiveLocker;

        return CanSeePlayerUnchecked(dist, prof);
    }

    private bool CanSeePlayerUnchecked(float dist, FloorProfile prof)
    {
        float range = (playerMovement != null && playerMovement.IsCrouching) ? prof.crouchSight : prof.sightRange;
        if (nightVision != null && nightVision.IsActive) range += nightVisionSightBonus;
        if (dist > range) return false;

        Vector3 eyeOrigin = transform.position + Vector3.up * 1.1f;
        Vector3 playerEye = player.position + Vector3.up * 1.35f;
        Vector3 dir = playerEye - eyeOrigin;
        float len = dir.magnitude;
        if (len < 0.05f) return true;

        if (Physics.Raycast(eyeOrigin, dir / len, out RaycastHit hit, len, ~0, QueryTriggerInteraction.Ignore))
            return hit.transform == player || hit.transform.IsChildOf(player);
        return true;
    }

    private bool MoveViaWaypoints(Vector3 goal, float speed)
    {
        if (SqrHorizontalDistance(transform.position, goal) < 0.2025f) return true;

        Vector3 eyeOrigin = transform.position + Vector3.up;
        Vector3 toGoal = (goal + Vector3.up) - eyeOrigin;
        float distToGoal = toGoal.magnitude;

        if (distToGoal > 0.1f && !Physics.Raycast(eyeOrigin, toGoal / distToGoal, distToGoal, ~0, QueryTriggerInteraction.Ignore))
        {
            MoveToward(goal, speed);
            return false;
        }

        // Si hay pared en medio, busca el waypoint mas conveniente hacia el objetivo
        var points = FloorWaypoints[currentFloor];
        int bestIdx = -1;
        float bestScore = float.MaxValue;
        for (int i = 0; i < points.Length; i++)
        {
            float dSelf = HorizontalDistance(transform.position, points[i]);
            if (dSelf < 0.4f) continue;
            float score = HorizontalDistance(points[i], goal) + dSelf * 0.35f;
            if (score < bestScore)
            {
                bestScore = score;
                bestIdx = i;
            }
        }

        MoveToward(bestIdx >= 0 ? points[bestIdx] : goal, speed);
        return false;
    }

    private void MoveToward(Vector3 target, float speed)
    {
        Vector3 flat = target - transform.position;
        flat.y = 0f;
        float dist = flat.magnitude;
        if (dist < 0.001f) return;

        Vector3 dir = flat / dist;
        transform.position += dir * Mathf.Min(speed * Time.deltaTime, dist);
        currentMoveSpeed = speed;
        Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 8f * Time.deltaTime);
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;
        animator.DissolveAmount = dissolve;
        animator.MoveSpeed = currentMoveSpeed;

        var targetMode = CurrentState switch
        {
            State.Chase => SebastianAnimator.PoseMode.Chase,
            State.Attacking or State.StrikeRecoil => SebastianAnimator.PoseMode.Attack,
            State.Investigate => SebastianAnimator.PoseMode.Investigate,
            State.Patrol => currentMoveSpeed > 0.15f ? SebastianAnimator.PoseMode.Patrol : SebastianAnimator.PoseMode.Idle,
            _ => SebastianAnimator.PoseMode.Idle
        };
        animator.SetMode(targetMode);
    }

    private void UpdateLighting()
    {
        if (auraLight == null) return;
        bool aggro = CurrentState == State.Chase || CurrentState == State.Attacking || CurrentState == State.StrikeRecoil;
        auraLight.color = Color.Lerp(auraLight.color, aggro ? ChaseAura : PatrolAura, 5f * Time.deltaTime);
        float baseIntensity = aggro ? 0.72f : 0.36f;
        float flicker = aggro ? Mathf.Sin(Time.time * 22f) * 0.18f : Mathf.Sin(Time.time * 2.8f) * 0.06f;
        auraLight.intensity = (baseIntensity + flicker) * (1f - dissolve);
    }

    private void UpdateAudio()
    {
        float dist = HorizontalDistance(transform.position, player.position);
        float nearFactor = dist < 13f ? Mathf.InverseLerp(13f, 2.5f, dist) : 0f;
        bool chasing = CurrentState == State.Chase;

        FearIntensity = Mathf.Clamp01(nearFactor * (chasing ? 1.15f : 0.45f) * (1f - dissolve));

        float targetVol = nearFactor * (chasing ? 0.72f : 0.55f);
        float targetPitch = chasing ? 1.26f : 1.0f;
        SetHeartbeat(targetVol, targetPitch);

        // El llanto largo solo suena cuando no te esta persiguiendo
        bool outsideChase = CurrentState == State.Patrol || CurrentState == State.Investigate;
        SetCryVolume(outsideChase ? 0.85f * (1f - dissolve) : 0f, outsideChase ? 2.5f : 14f);

        // En persecucion reproduce el llanto tenebroso distorsionado en vez de sonidos genericos
        voiceCooldown -= Time.deltaTime;
        if (voiceCooldown <= 0f)
        {
            if (chasing)
            {
                voiceCooldown = Random.Range(3.8f, 5.5f);
                PlayVoice(sobClip != null ? sobClip : whisperClip, 0.90f);
            }
            else
            {
                voiceCooldown = Random.Range(9f, 15f);
                PlayVoice(whisperClip, 0.42f);
            }
        }
    }

    private void SetCryVolume(float volume, float speed)
    {
        if (crySource == null || cryLoopClip == null) return;
        if (volume > 0.001f && !crySource.isPlaying) crySource.Play();
        crySource.volume = Mathf.MoveTowards(crySource.volume, volume, speed * Time.deltaTime);
    }

    private void PlayVoice(AudioClip clip, float volume)
    {
        if (voiceSource != null && clip != null) voiceSource.PlayOneShot(clip, volume);
    }

    private void SetHeartbeat(float volume, float pitch)
    {
        if (heartbeatSource == null) return;
        heartbeatSource.volume = Mathf.Lerp(heartbeatSource.volume, volume, 5f * Time.deltaTime);
        heartbeatSource.pitch = Mathf.Lerp(heartbeatSource.pitch, pitch, 5f * Time.deltaTime);
    }

    private void SetVisualVisible(bool visible)
    {
        if (visualVisible == visible && visualRoot != null && visualRoot.gameObject.activeSelf == visible) return;
        visualVisible = visible;
        if (visualRoot != null) visualRoot.gameObject.SetActive(visible);
        if (auraLight != null) auraLight.enabled = visible;
    }

    private static int GetFloor(float y) => Mathf.Clamp(Mathf.RoundToInt(y / 4f), 0, Profiles.Length - 1);

    private static float SqrHorizontalDistance(Vector3 a, Vector3 b)
    {
        float dx = a.x - b.x;
        float dz = a.z - b.z;
        return dx * dx + dz * dz;
    }

    private static float HorizontalDistance(Vector3 a, Vector3 b) => Mathf.Sqrt(SqrHorizontalDistance(a, b));
}
