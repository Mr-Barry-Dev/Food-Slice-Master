// using UnityEngine;
// using System.Collections;

// // ============================================================
// // BOSS ROTATION - 10 alag alag rotation modes
// // OtherGameManager2 me koi change nahi chahiye.
// // Wo pehle jaisa hi shapeRotation.SetTarget(fruitSpawnPoint) call karega.
// // ============================================================

// public class BossRotation : MonoBehaviour
// {
//     // ============================================================
//     // MODES
//     // ============================================================

//     public enum RotationMode
//     {
//         RandomMix,        // Purana boss: random speed + random direction + kabhi kabhi rukna
//         Clockwise,        // Lagatar ghadi ki disha me
//         AntiClockwise,    // Lagatar ghadi ki ulti disha me
//         Pendulum,         // Jhoole jaisa idhar-udhar
//         SpeedUpSlowDown,  // Dheere -> tez -> dheere (loop)
//         PingPong,         // Clockwise -> ruk -> Anti-clockwise -> ruk ...
//         TickStep,         // Ghadi ki suyi jaisa: jhatke se ghoomo, ruko
//         Burst,            // Dheere dheere, phir achanak bahut tez
//         Wobble,           // Ghoomte hue halka halka hilna
//         SmoothRandom      // RandomMix jaisa, par speed jhatke se nahi, smooth badalti hai
//     }

//     public enum ModeSelection
//     {
//         Fixed,            // Hamesha upar wala Rotation Mode
//         RandomEachShape,  // Har naye shape par random mode
//         CycleEachShape    // Har naye shape par list ka agla mode (1, 2, 3 ...)
//     }


//     // ============================================================
//     // MODE SETTINGS
//     // ============================================================

//     [Header("===== MODE =====")]

//     [Tooltip("Mode Selection = Fixed ho to ye mode chalega.")]
//     public RotationMode rotationMode = RotationMode.RandomMix;

//     [Tooltip("Fixed: hamesha same mode. RandomEachShape: har shape par random. CycleEachShape: har shape par agla mode.")]
//     public ModeSelection modeSelection = ModeSelection.Fixed;

//     [Tooltip("Random/Cycle me sirf ye modes aayenge. Khali chhodo to saare modes aayenge.")]
//     public RotationMode[] allowedModes;


//     // ============================================================
//     // 1. RANDOM MIX (purana boss) + 10. SMOOTH RANDOM
//     // ============================================================

//     [Header("===== RANDOM MIX / SMOOTH RANDOM =====")]
//     public float minSpeed = 150f;
//     public float maxSpeed = 400f;

//     [Range(0f, 1f)]
//     public float stopChance = 0.4f;

//     public float stopDuration = 0.5f;

//     public float minChangeTime = 0.5f;
//     public float maxChangeTime = 2f;

//     [Tooltip("Sirf Smooth Random: speed kitni jaldi badle (degree/sec^2).")]
//     public float smoothAcceleration = 400f;


//     // ============================================================
//     // 2-3. CLOCKWISE / ANTI-CLOCKWISE
//     // ============================================================

//     [Header("===== CLOCKWISE / ANTI-CLOCKWISE =====")]
//     public float constantSpeed = 200f;


//     // ============================================================
//     // 4. PENDULUM
//     // ============================================================

//     [Header("===== PENDULUM =====")]
//     [Tooltip("Dono taraf kitne degree tak jhoolega.")]
//     public float swingAngle = 60f;

//     [Tooltip("Jitna zyada, utna tez jhoolega.")]
//     public float swingSpeed = 2f;


//     // ============================================================
//     // 5. SPEED UP / SLOW DOWN
//     // ============================================================

//     [Header("===== SPEED UP / SLOW DOWN =====")]
//     public float pulseMaxSpeed = 450f;

//     [Tooltip("Ek poora dheere-tez-dheere cycle kitne second ka.")]
//     public float pulseCycleTime = 3f;

//     public bool pulseClockwise = true;


//     // ============================================================
//     // 6. PING PONG
//     // ============================================================

//     [Header("===== PING PONG =====")]
//     public float pingPongSpeed = 250f;

//     [Tooltip("Ek direction me kitni der ghoomega.")]
//     public float pingPongTime = 1.5f;

//     [Tooltip("Direction badalne se pehle kitni der rukega.")]
//     public float pingPongPause = 0.3f;


//     // ============================================================
//     // 7. TICK STEP
//     // ============================================================

//     [Header("===== TICK STEP =====")]
//     [Tooltip("Har jhatke me kitne degree ghoomega. Square ke liye 90 accha lagta hai.")]
//     public float stepAngle = 45f;

//     [Tooltip("Ek jhatka kitne second me poora hoga.")]
//     public float stepTurnTime = 0.2f;

//     [Tooltip("Har jhatke ke baad kitni der rukega.")]
//     public float stepPause = 0.4f;

//     public bool stepClockwise = true;


//     // ============================================================
//     // 8. BURST
//     // ============================================================

//     [Header("===== BURST =====")]
//     public float burstSlowSpeed = 60f;
//     public float burstFastSpeed = 600f;
//     public float burstSlowTime = 1.5f;
//     public float burstFastTime = 0.4f;

//     [Range(0f, 1f)]
//     [Tooltip("Har burst ke baad direction badalne ka chance.")]
//     public float burstFlipChance = 0.3f;


//     // ============================================================
//     // 9. WOBBLE
//     // ============================================================

//     [Header("===== WOBBLE =====")]
//     public float wobbleBaseSpeed = 150f;

//     [Tooltip("Kitne degree tak hilega.")]
//     public float wobbleAmount = 20f;

//     [Tooltip("Kitni jaldi hilega.")]
//     public float wobbleFrequency = 6f;


//     // ============================================================
//     // FRUIT SELF SPIN (optional)
//     // ============================================================

//     [Header("===== FRUIT SELF SPIN =====")]
//     [Tooltip("ON: har fruit apni jagah par bhi ghoomega (shape ke saath saath).")]
//     public bool spinFruits = false;

//     public float fruitSpinSpeed = 180f;


//     // ============================================================
//     // INTERNAL
//     // ============================================================

//     private Transform target;

//     private float angle;          // shape ka main angle
//     private float extraAngle;     // wobble ka extra hilna
//     private float currentSpeed;
//     private float targetSpeed;
//     private bool useSmoothSpeed;

//     private Coroutine rotationRoutine;

//     private RotationMode activeMode;
//     private bool hasActiveMode = false;
//     private int cycleIndex = -1;

//     // Debug ke liye: abhi kaunsa mode chal raha hai
//     public RotationMode ActiveMode => activeMode;


//     // ============================================================
//     // ENABLE / DISABLE
//     // ============================================================

//     private void OnEnable()
//     {
//         if (target != null)
//         {
//             StartRotation();
//         }
//     }

//     private void OnDisable()
//     {
//         StopRotation();
//     }


//     // ============================================================
//     // SET TARGET (GameManager current formation yahan bhejega)
//     // ============================================================

//     public void SetTarget(Transform newTarget)
//     {
//         // Purane target ki rotation reset
//         if (target != null)
//         {
//             target.localRotation = Quaternion.identity;
//         }

//         target = newTarget;

//         angle = 0f;
//         extraAngle = 0f;
//         currentSpeed = 0f;
//         targetSpeed = 0f;

//         if (target != null)
//         {
//             target.localRotation = Quaternion.identity;

//             PickMode();

//             if (isActiveAndEnabled)
//             {
//                 StartRotation();
//             }
//         }
//         else
//         {
//             StopRotation();
//         }
//     }


//     // ============================================================
//     // CODE SE MODE BADLO (optional, jaise level ke hisaab se)
//     // ============================================================

//     public void SetMode(RotationMode mode)
//     {
//         rotationMode = mode;
//         activeMode = mode;
//         hasActiveMode = true;

//         if (target != null && isActiveAndEnabled)
//         {
//             StartRotation();
//         }
//     }


//     // ============================================================
//     // APPLY ROTATION
//     // LateUpdate isliye taaki coroutine ki value usi frame me lag jaye
//     // ============================================================

//     private void LateUpdate()
//     {
//         if (target == null)
//             return;

//         float dt = Time.deltaTime;

//         if (useSmoothSpeed)
//         {
//             currentSpeed = Mathf.MoveTowards(
//                 currentSpeed,
//                 targetSpeed,
//                 smoothAcceleration * dt
//             );
//         }

//         angle += currentSpeed * dt;
//         angle = Mathf.Repeat(angle, 360f);

//         target.localRotation = Quaternion.Euler(0f, 0f, angle + extraAngle);


//         if (spinFruits)
//         {
//             for (int i = 0; i < target.childCount; i++)
//             {
//                 target.GetChild(i).Rotate(0f, 0f, fruitSpinSpeed * dt, Space.Self);
//             }
//         }
//     }


//     // ============================================================
//     // MODE CHOOSE
//     // ============================================================

//     private void PickMode()
//     {
//         RotationMode[] list = GetModeList();

//         switch (modeSelection)
//         {
//             case ModeSelection.Fixed:
//                 activeMode = rotationMode;
//                 break;

//             case ModeSelection.RandomEachShape:
//                 RotationMode pick = list[Random.Range(0, list.Length)];

//                 // Lagatar same mode na aaye
//                 if (hasActiveMode && list.Length > 1)
//                 {
//                     int safety = 0;

//                     while (pick == activeMode && safety < 20)
//                     {
//                         pick = list[Random.Range(0, list.Length)];
//                         safety++;
//                     }
//                 }

//                 activeMode = pick;
//                 break;

//             case ModeSelection.CycleEachShape:
//                 cycleIndex = (cycleIndex + 1) % list.Length;
//                 activeMode = list[cycleIndex];
//                 break;
//         }

//         hasActiveMode = true;
//     }

//     private RotationMode[] GetModeList()
//     {
//         if (allowedModes != null && allowedModes.Length > 0)
//             return allowedModes;

//         return (RotationMode[])System.Enum.GetValues(typeof(RotationMode));
//     }


//     // ============================================================
//     // START / STOP
//     // ============================================================

//     private void StartRotation()
//     {
//         StopRotation();

//         if (!hasActiveMode)
//         {
//             activeMode = rotationMode;
//             hasActiveMode = true;
//         }

//         useSmoothSpeed = false;
//         extraAngle = 0f;
//         currentSpeed = 0f;

//         rotationRoutine = StartCoroutine(GetRoutine(activeMode));
//     }

//     private void StopRotation()
//     {
//         if (rotationRoutine != null)
//         {
//             StopCoroutine(rotationRoutine);
//             rotationRoutine = null;
//         }

//         currentSpeed = 0f;
//         targetSpeed = 0f;
//         useSmoothSpeed = false;
//     }

//     private IEnumerator GetRoutine(RotationMode mode)
//     {
//         switch (mode)
//         {
//             case RotationMode.Clockwise:       return ClockwiseRoutine();
//             case RotationMode.AntiClockwise:   return AntiClockwiseRoutine();
//             case RotationMode.Pendulum:        return PendulumRoutine();
//             case RotationMode.SpeedUpSlowDown: return SpeedUpSlowDownRoutine();
//             case RotationMode.PingPong:        return PingPongRoutine();
//             case RotationMode.TickStep:        return TickStepRoutine();
//             case RotationMode.Burst:           return BurstRoutine();
//             case RotationMode.Wobble:          return WobbleRoutine();
//             case RotationMode.SmoothRandom:    return SmoothRandomRoutine();
//             default:                           return RandomMixRoutine();
//         }
//     }


//     // ============================================================
//     // HELPERS
//     // ============================================================

//     private int RandomDirection()
//     {
//         return Random.Range(0, 2) == 0 ? -1 : 1;
//     }

//     // Unity 2D me +Z = anti-clockwise, -Z = clockwise
//     private const int CW = -1;
//     private const int CCW = 1;


//     // ============================================================
//     // 1. RANDOM MIX (purana boss wala behaviour)
//     // ============================================================

//     private IEnumerator RandomMixRoutine()
//     {
//         while (true)
//         {
//             currentSpeed = Random.Range(minSpeed, maxSpeed) * RandomDirection();

//             yield return new WaitForSeconds(
//                 Random.Range(minChangeTime, maxChangeTime)
//             );

//             if (Random.value <= stopChance)
//             {
//                 currentSpeed = 0f;

//                 yield return new WaitForSeconds(stopDuration);
//             }
//         }
//     }


//     // ============================================================
//     // 2. CLOCKWISE
//     // ============================================================

//     private IEnumerator ClockwiseRoutine()
//     {
//         currentSpeed = constantSpeed * CW;
//         yield break;
//     }


//     // ============================================================
//     // 3. ANTI-CLOCKWISE
//     // ============================================================

//     private IEnumerator AntiClockwiseRoutine()
//     {
//         currentSpeed = constantSpeed * CCW;
//         yield break;
//     }


//     // ============================================================
//     // 4. PENDULUM
//     // ============================================================

//     private IEnumerator PendulumRoutine()
//     {
//         currentSpeed = 0f;
//         float t = 0f;

//         while (true)
//         {
//             t += Time.deltaTime;
//             angle = Mathf.Sin(t * swingSpeed) * swingAngle;
//             yield return null;
//         }
//     }


//     // ============================================================
//     // 5. SPEED UP / SLOW DOWN
//     // ============================================================

//     private IEnumerator SpeedUpSlowDownRoutine()
//     {
//         int dir = pulseClockwise ? CW : CCW;
//         float cycle = Mathf.Max(0.1f, pulseCycleTime);
//         float t = 0f;

//         while (true)
//         {
//             t += Time.deltaTime;

//             // 0 se shuru, max tak, phir wapas 0
//             float k = (1f - Mathf.Cos(t * 2f * Mathf.PI / cycle)) * 0.5f;

//             currentSpeed = k * pulseMaxSpeed * dir;
//             yield return null;
//         }
//     }


//     // ============================================================
//     // 6. PING PONG
//     // ============================================================

//     private IEnumerator PingPongRoutine()
//     {
//         int dir = CW;

//         while (true)
//         {
//             currentSpeed = pingPongSpeed * dir;
//             yield return new WaitForSeconds(Mathf.Max(0.05f, pingPongTime));

//             currentSpeed = 0f;
//             yield return new WaitForSeconds(pingPongPause);

//             dir = -dir;
//         }
//     }


//     // ============================================================
//     // 7. TICK STEP
//     // ============================================================

//     private IEnumerator TickStepRoutine()
//     {
//         currentSpeed = 0f;
//         int dir = stepClockwise ? CW : CCW;
//         float turnTime = Mathf.Max(0.01f, stepTurnTime);

//         while (true)
//         {
//             float from = angle;
//             float to = from + stepAngle * dir;
//             float t = 0f;

//             while (t < turnTime)
//             {
//                 t += Time.deltaTime;
//                 float k = Mathf.SmoothStep(0f, 1f, t / turnTime);
//                 angle = Mathf.Lerp(from, to, k);
//                 yield return null;
//             }

//             angle = to;

//             yield return new WaitForSeconds(stepPause);
//         }
//     }


//     // ============================================================
//     // 8. BURST
//     // ============================================================

//     private IEnumerator BurstRoutine()
//     {
//         int dir = RandomDirection();

//         while (true)
//         {
//             currentSpeed = burstSlowSpeed * dir;
//             yield return new WaitForSeconds(Mathf.Max(0.05f, burstSlowTime));

//             currentSpeed = burstFastSpeed * dir;
//             yield return new WaitForSeconds(Mathf.Max(0.05f, burstFastTime));

//             if (Random.value <= burstFlipChance)
//             {
//                 dir = -dir;
//             }
//         }
//     }


//     // ============================================================
//     // 9. WOBBLE
//     // ============================================================

//     private IEnumerator WobbleRoutine()
//     {
//         currentSpeed = wobbleBaseSpeed * RandomDirection();
//         float t = 0f;

//         while (true)
//         {
//             t += Time.deltaTime;
//             extraAngle = Mathf.Sin(t * wobbleFrequency) * wobbleAmount;
//             yield return null;
//         }
//     }


//     // ============================================================
//     // 10. SMOOTH RANDOM
//     // ============================================================

//     private IEnumerator SmoothRandomRoutine()
//     {
//         useSmoothSpeed = true;

//         while (true)
//         {
//             targetSpeed = Random.Range(minSpeed, maxSpeed) * RandomDirection();

//             yield return new WaitForSeconds(
//                 Random.Range(minChangeTime, maxChangeTime)
//             );

//             if (Random.value <= stopChance)
//             {
//                 targetSpeed = 0f;

//                 yield return new WaitForSeconds(stopDuration);
//             }
//         }
//     }
// }


using UnityEngine;
using System.Collections;

// ============================================================
// BOSS ROTATION (SIMPLE)
//
// - Level ke har stage me alag rotation aata hai
// - Last stage me HARD rotation aata hai
// - Har stage ka rotation FIX rehta hai (gameId + level + stage se).
//   Game over / retry / reload par same stage me same rotation milega.
//
// Inspector me kuch set karne ki zaroorat nahi. Sirf speed chahe to badlo.
// ============================================================

public class BossRotation : MonoBehaviour
{
    // ============================================================
    // ROTATION TYPES
    // ============================================================

    private enum RotationMode
    {
        // ----- Normal stages -----
        Clockwise,
        AntiClockwise,
        Pendulum,
        SpeedUpSlowDown,
        PingPong,
        TickStep,
        Wobble,

        // ----- Last stage (hard) -----
        Burst,
        SmoothRandom,
        StopAndGo
    }

    private static readonly RotationMode[] NormalModes =
    {
        RotationMode.Clockwise,
        RotationMode.AntiClockwise,
        RotationMode.Pendulum,
        RotationMode.SpeedUpSlowDown,
        RotationMode.PingPong,
        RotationMode.TickStep,
        RotationMode.Wobble
    };

    private static readonly RotationMode[] HardModes =
    {
        RotationMode.Burst,
        RotationMode.SmoothRandom,
        RotationMode.StopAndGo
    };


    // ============================================================
    // INSPECTOR (sirf 2 cheezein)
    // ============================================================

    [Header("===== SPEED =====")]

    [Tooltip("Normal stages ki speed. Jitna zyada, utna tez.")]
    public float normalSpeed = 200f;

    [Tooltip("Last (hard) stage ki speed. Jitna zyada, utna mushkil.")]
    public float hardSpeed = 300f;

    [Header("===== DEBUG (sirf dekhne ke liye) =====")]

    [Tooltip("Abhi kaunsa rotation chal raha hai. Isse badalne ka koi asar nahi.")]
    [SerializeField] private string currentRotation = "-";


    // ============================================================
    // INTERNAL
    // ============================================================

    private Transform target;

    private float angle;
    private float extraAngle;
    private float currentSpeed;
    private float targetSpeed;
    private float smoothAcceleration;
    private bool useSmoothSpeed;

    private Coroutine rotationRoutine;

    private RotationMode activeMode = RotationMode.Clockwise;

    // Har stage ka apna fixed random (taaki retry par same behaviour)
    private System.Random rng = new System.Random(1);

    // Unity 2D me +Z = anti-clockwise, -Z = clockwise
    private const int CW = -1;
    private const int CCW = 1;


    // ============================================================
    // GAME MANAGER YE CALL KAREGA (SetTarget se pehle)
    // ============================================================

    public void SetStage(string gameId, int level, int stageIndex, bool isLastStage)
    {
        BuildLevelPlan(gameId, level);

        if (isLastStage)
        {
            // Last stage: is level ka hard rotation
            activeMode = planHard;
        }
        else
        {
            // Normal stages: stage 1 = plan[0], stage 2 = plan[1] ...
            // Ek level me har stage ka rotation alag hota hai.
            activeMode = planNormal[stageIndex % planNormal.Length];
        }

        // Is stage ki speed / direction wali randomness bhi fix
        rng = new System.Random(MakeSeed(gameId, level, stageIndex + 1));

        currentRotation =
            "Stage " + (stageIndex + 1) + ": " + activeMode +
            (isLastStage ? " (HARD)" : "");
    }

    // ============================================================
    // LEVEL PLAN (har level ke rotations)
    //
    // Level 1 se current level tak ek-ek karke plan banta hai.
    // Har level ka plan pichle level se ALAG hota hai:
    //   - kisi bhi stage me pichle level wala same rotation nahi
    //   - hard stage me pichle level wala same hard rotation nahi
    // Ye sab gameId + level se fixed hai, isliye ek baar jo plan ban gaya
    // wo hamesha wahi rahega (game over / retry / app band karke kholne par bhi).
    // ============================================================

    private string planGameId = null;
    private int planLevel = -1;
    private RotationMode[] planNormal = (RotationMode[])NormalModes.Clone();
    private RotationMode planHard = RotationMode.Burst;

    private void BuildLevelPlan(string gameId, int level)
    {
        if (gameId == null)
            gameId = "";

        level = Mathf.Max(1, level);

        // Same level ka plan pehle se bana hai to dobara mat banao
        if (planGameId == gameId && planLevel == level)
            return;

        RotationMode[] prevNormal = null;
        RotationMode prevHard = RotationMode.Burst;
        bool hasPrev = false;

        RotationMode[] normal = null;
        RotationMode hard = RotationMode.Burst;

        for (int lv = 1; lv <= level; lv++)
        {
            System.Random r = new System.Random(MakeSeed(gameId, lv, 0));

            // ----- Normal stages -----
            normal = null;

            for (int attempt = 0; attempt < 50; attempt++)
            {
                RotationMode[] candidate = Shuffle(NormalModes, r);

                if (!hasPrev || DifferentAtEveryStage(candidate, prevNormal))
                {
                    normal = candidate;
                    break;
                }
            }

            if (normal == null)
            {
                // Backup: pichle plan ko ek jagah khiska do (har stage alag ho jaata hai)
                normal = new RotationMode[prevNormal.Length];

                for (int i = 0; i < normal.Length; i++)
                {
                    normal[i] = prevNormal[(i + 1) % prevNormal.Length];
                }
            }

            // ----- Hard stage -----
            hard = HardModes[r.Next(HardModes.Length)];

            if (hasPrev && hard == prevHard)
            {
                int index = System.Array.IndexOf(HardModes, hard);
                int step = 1 + r.Next(HardModes.Length - 1);
                hard = HardModes[(index + step) % HardModes.Length];
            }

            prevNormal = normal;
            prevHard = hard;
            hasPrev = true;
        }

        planNormal = normal;
        planHard = hard;
        planGameId = gameId;
        planLevel = level;
    }

    private RotationMode[] Shuffle(RotationMode[] source, System.Random r)
    {
        RotationMode[] list = (RotationMode[])source.Clone();

        for (int i = list.Length - 1; i > 0; i--)
        {
            int j = r.Next(i + 1);
            RotationMode temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }

        return list;
    }

    private bool DifferentAtEveryStage(RotationMode[] a, RotationMode[] b)
    {
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] == b[i])
                return false;
        }

        return true;
    }


    private int MakeSeed(string gameId, int level, int extra)
    {
        int seed = 53;

        if (!string.IsNullOrEmpty(gameId))
        {
            for (int i = 0; i < gameId.Length; i++)
            {
                seed = unchecked(seed * 31 + gameId[i]);
            }
        }

        seed = unchecked(seed * 31 + level);
        seed = unchecked(seed * 31 + extra);

        return seed;
    }


    // ============================================================
    // SET TARGET (GameManager formation yahan bhejega)
    // ============================================================

    public void SetTarget(Transform newTarget)
    {
        if (target != null)
        {
            target.localRotation = Quaternion.identity;
        }

        StopRotation();

        target = newTarget;

        angle = 0f;
        extraAngle = 0f;

        if (target != null)
        {
            target.localRotation = Quaternion.identity;

            if (isActiveAndEnabled)
            {
                StartRotation();
            }
        }
    }


    // ============================================================
    // ENABLE / DISABLE
    // ============================================================

    private void OnEnable()
    {
        if (target != null)
        {
            StartRotation();
        }
    }

    private void OnDisable()
    {
        StopRotation();
    }


    // ============================================================
    // APPLY ROTATION
    // ============================================================

    private void LateUpdate()
    {
        if (target == null)
            return;

        float dt = Time.deltaTime;

        if (useSmoothSpeed)
        {
            currentSpeed = Mathf.MoveTowards(
                currentSpeed,
                targetSpeed,
                smoothAcceleration * dt
            );
        }

        angle += currentSpeed * dt;
        angle = Mathf.Repeat(angle, 360f);

        target.localRotation = Quaternion.Euler(0f, 0f, angle + extraAngle);
    }


    // ============================================================
    // START / STOP
    // ============================================================

    private void StartRotation()
    {
        StopRotation();

        extraAngle = 0f;

        rotationRoutine = StartCoroutine(GetRoutine(activeMode));
    }

    private void StopRotation()
    {
        if (rotationRoutine != null)
        {
            StopCoroutine(rotationRoutine);
            rotationRoutine = null;
        }

        currentSpeed = 0f;
        targetSpeed = 0f;
        useSmoothSpeed = false;
    }

    private IEnumerator GetRoutine(RotationMode mode)
    {
        switch (mode)
        {
            case RotationMode.Clockwise:       return ConstantRoutine(CW);
            case RotationMode.AntiClockwise:   return ConstantRoutine(CCW);
            case RotationMode.Pendulum:        return PendulumRoutine();
            case RotationMode.SpeedUpSlowDown: return SpeedUpSlowDownRoutine();
            case RotationMode.PingPong:        return PingPongRoutine();
            case RotationMode.TickStep:        return TickStepRoutine();
            case RotationMode.Wobble:          return WobbleRoutine();
            case RotationMode.Burst:           return BurstRoutine();
            case RotationMode.SmoothRandom:    return SmoothRandomRoutine();
            default:                           return StopAndGoRoutine();
        }
    }


    // ============================================================
    // HELPERS (fixed random)
    // ============================================================

    private int RandomDirection()
    {
        return rng.Next(2) == 0 ? CW : CCW;
    }

    private float RandomRange(float min, float max)
    {
        return min + (float)rng.NextDouble() * (max - min);
    }


    // ============================================================
    // NORMAL: CLOCKWISE / ANTI-CLOCKWISE
    // ============================================================

    private IEnumerator ConstantRoutine(int dir)
    {
        currentSpeed = normalSpeed * dir;
        yield break;
    }


    // ============================================================
    // NORMAL: PENDULUM (jhoola)
    // ============================================================

    private IEnumerator PendulumRoutine()
    {
        currentSpeed = 0f;

        float swingAngle = 70f;
        float swingSpeed = normalSpeed / 90f;
        float t = 0f;

        while (true)
        {
            t += Time.deltaTime;
            angle = Mathf.Sin(t * swingSpeed) * swingAngle;
            yield return null;
        }
    }


    // ============================================================
    // NORMAL: SPEED UP / SLOW DOWN
    // ============================================================

    private IEnumerator SpeedUpSlowDownRoutine()
    {
        int dir = RandomDirection();
        float maxSpeed = normalSpeed * 2f;
        float cycle = 3f;
        float t = 0f;

        while (true)
        {
            t += Time.deltaTime;

            float k = (1f - Mathf.Cos(t * 2f * Mathf.PI / cycle)) * 0.5f;

            currentSpeed = k * maxSpeed * dir;
            yield return null;
        }
    }


    // ============================================================
    // NORMAL: PING PONG (idhar ghoomo, ruko, udhar ghoomo)
    // ============================================================

    private IEnumerator PingPongRoutine()
    {
        int dir = RandomDirection();

        while (true)
        {
            currentSpeed = normalSpeed * 1.2f * dir;
            yield return new WaitForSeconds(1.5f);

            currentSpeed = 0f;
            yield return new WaitForSeconds(0.3f);

            dir = -dir;
        }
    }


    // ============================================================
    // NORMAL: TICK STEP (ghadi ki suyi jaisa jhatka)
    // ============================================================

    private IEnumerator TickStepRoutine()
    {
        currentSpeed = 0f;

        int dir = RandomDirection();
        float stepAngle = 90f;
        float turnTime = 0.25f;
        float pause = Mathf.Clamp(90f / Mathf.Max(1f, normalSpeed), 0.2f, 1f);

        while (true)
        {
            float from = angle;
            float to = from + stepAngle * dir;
            float t = 0f;

            while (t < turnTime)
            {
                t += Time.deltaTime;
                float k = Mathf.SmoothStep(0f, 1f, t / turnTime);
                angle = Mathf.Lerp(from, to, k);
                yield return null;
            }

            angle = to;

            yield return new WaitForSeconds(pause);
        }
    }


    // ============================================================
    // NORMAL: WOBBLE (ghoomte hue hilna)
    // ============================================================

    private IEnumerator WobbleRoutine()
    {
        currentSpeed = normalSpeed * 0.8f * RandomDirection();
        float t = 0f;

        while (true)
        {
            t += Time.deltaTime;
            extraAngle = Mathf.Sin(t * 6f) * 20f;
            yield return null;
        }
    }


    // ============================================================
    // HARD: BURST (dheere, phir achanak bahut tez)
    // ============================================================

    private IEnumerator BurstRoutine()
    {
        int dir = RandomDirection();

        while (true)
        {
            currentSpeed = hardSpeed * 0.2f * dir;
            yield return new WaitForSeconds(1.2f);

            currentSpeed = hardSpeed * 1.6f * dir;
            yield return new WaitForSeconds(0.4f);

            if (rng.NextDouble() < 0.4)
            {
                dir = -dir;
            }
        }
    }


    // ============================================================
    // HARD: SMOOTH RANDOM (speed aur direction smooth badalte rehte hain)
    // ============================================================

    private IEnumerator SmoothRandomRoutine()
    {
        useSmoothSpeed = true;
        smoothAcceleration = hardSpeed * 1.5f;

        while (true)
        {
            targetSpeed = RandomRange(hardSpeed * 0.5f, hardSpeed * 1.2f) * RandomDirection();

            yield return new WaitForSeconds(RandomRange(0.6f, 1.6f));

            if (rng.NextDouble() < 0.25)
            {
                targetSpeed = 0f;
                yield return new WaitForSeconds(0.4f);
            }
        }
    }


    // ============================================================
    // HARD: STOP AND GO (purane boss jaisa: random speed, achanak rukna)
    // ============================================================

    private IEnumerator StopAndGoRoutine()
    {
        while (true)
        {
            currentSpeed = RandomRange(hardSpeed * 0.5f, hardSpeed * 1.2f) * RandomDirection();

            yield return new WaitForSeconds(RandomRange(0.5f, 1.5f));

            if (rng.NextDouble() < 0.35)
            {
                currentSpeed = 0f;
                yield return new WaitForSeconds(0.4f);
            }
        }
    }
}