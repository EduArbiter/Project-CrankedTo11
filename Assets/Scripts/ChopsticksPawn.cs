using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Assertions;

public class ChopsticksPawn : MonoBehaviour
{
    [Header("Settings")] 
    [SerializeField] private int startingFingers = 1;
    [SerializeField] private int maxFingers = 5;
    public int MaxFingers => maxFingers;

    [Header("References")] 
    [SerializeField] private GameObject leftHandObject;
    [SerializeField] private GameObject rightHandObject;
    [SerializeField] private Animator leftHandAnimator;
    [SerializeField] private Animator rightHandAnimator;

    [SerializeField] private ChopsticksPawn opponent;
    public ChopsticksPawn Opponent => opponent;
    
    [Header("Readonly - For Debugging")]
    [SerializeField] private Hand leftHand;
    [SerializeField] private Hand rightHand;

    [SerializeField] private bool isLeftHandOut = false;
    [SerializeField] private bool isRightHandOut = false;
    
    [SerializeField] private bool isMyTurn = false;

    // Data exposed for visuals and the AI decision-making
    public int LeftFingers => leftHand.fingers;
    public int RightFingers => rightHand.fingers;

    // for player controller
    public Hand LeftHand => leftHand;
    public Hand RightHand => rightHand;

    public bool IsMyTurn
    {
        get => isMyTurn;
        set
        {
            isMyTurn = value;
            if (isMyTurn)
            {
                DeselectHand();
                OnMyTurn?.Invoke(this);
            }
        }
    }
    
    public bool IsHandOut(HandSide side) => side == HandSide.Left ? isLeftHandOut : side == HandSide.Right && isRightHandOut;
    
    public bool IsBothHandsOut => isLeftHandOut && isRightHandOut;

    public Hand currentHandSelected;

    // Provides self reference and what hand was deactivated
    public Action<ChopsticksPawn, HandSide> OnHandDeactivated;
    // Provides self reference, what side it attacked, and the attacking hand
    public Action<ChopsticksPawn, Hand, Hand> OnAttackedHand;
    // Provides self reference and the new total fingers per-hand
    public Action<ChopsticksPawn, Hand, Hand> OnSplitHand;
    // Provides self reference and the new total fingers per-hand
    public Action<ChopsticksPawn, int> OnRevivedHand;
    // provides self reference and the merged hand
    public Action<ChopsticksPawn, Hand> OnMergeHand;
    // Tells external scripts when it is this pawn's turn to act
    public Action<ChopsticksPawn> OnMyTurn;
    // Tells external scripts when this pawn has taken its action
    public Action<ChopsticksPawn> OnMoveCompleted; 
    
    public enum HandSide
    {
        None,
        Left,
        Right
    }

    [Serializable]
    public class Hand
    {
        public HandSide handSide;
        public int fingers;
    }

    private void Awake()
    {
        // initialise hand 
        leftHand.handSide = HandSide.Left;
        rightHand.handSide = HandSide.Right;

        leftHand.fingers = startingFingers;
        rightHand.fingers = startingFingers;
    }

    private void Start()
    {
        // anim from 5 to 1 at the start
        PlayFingerAnimation(leftHandAnimator, 5, startingFingers);
        PlayFingerAnimation(rightHandAnimator, 5, startingFingers);
    }

    private void OnValidate()
    {
        if (startingFingers > maxFingers)
        {
            Debug.LogError($"Starting Fingers ({startingFingers}) set Greater than Max Fingers ({maxFingers}).\nStarting Fingers Reduced to Max Fingers");
            startingFingers = maxFingers;
        }
        // Ensure that the finger counts are not started too low
        Assert.IsTrue(startingFingers > 0, "startingFingers > 0");
        Assert.IsTrue(maxFingers > 0, "maxFingers > 0");
        
        leftHand.fingers = rightHand.fingers = startingFingers;
        isLeftHandOut = isRightHandOut = false;

        leftHand.handSide = HandSide.Left;
        rightHand.handSide = HandSide.Right;
    }
    
    public void SelectHand(Hand hand)
    {
        Assert.IsTrue(isMyTurn);
        if (hand == null) return;

        bool isOwnHand = hand == leftHand || hand == rightHand;
        if (isOwnHand)
        {
            if (hand.fingers > 0)
            {
                currentHandSelected = hand;
            }
            return;
        }
        
        if (currentHandSelected != null && currentHandSelected.handSide != HandSide.None)
        {
            AttackHand(hand, currentHandSelected);
        }
    }

    public void AttackHand(Hand targetHand, Hand attackingHand)
    {
        Assert.IsTrue(isMyTurn);
        Assert.IsNotNull(targetHand);
        Assert.IsNotNull(attackingHand);

        if (attackingHand.fingers <= 0 || IsHandOut(attackingHand.handSide))
            return;

        if (targetHand.fingers <= 0 || opponent.IsHandOut(targetHand.handSide))
            return;
        
        opponent.ReceiveAttack(targetHand, attackingHand.fingers);
        
        //DeselectHand(); // Will be called by attack animation at the end

        if (attackingHand.handSide == HandSide.Left)
        {
            PlayAttackAnimation(leftHandAnimator, attackingHand, targetHand);
        }
        else
        {
            PlayAttackAnimation(rightHandAnimator, attackingHand, targetHand); 
        }
        
        OnAttackedHand?.Invoke(this, targetHand, attackingHand);
        OnMoveCompleted?.Invoke(this);
    }

    public bool SplitHand(Hand targetHand, Hand initialHand)
    {
        Assert.IsTrue(isMyTurn);
        Assert.IsTrue(initialHand.handSide != HandSide.None);

        if (initialHand == targetHand || initialHand.fingers <= 0)
            return false;

        // store previous count (for animation)
        int previousInitialCount = initialHand.fingers;
        int previousTargetCount = targetHand.fingers;
        bool isMerge = false;

        // initial side is bigger -> split and initial side stays the larger side
        if (initialHand.fingers > targetHand.fingers)
        {
            // Get the total fingers on both hands
            int totalFingers = initialHand.fingers + targetHand.fingers;
            // Get half, rounded up, of the totalFingers
            int halfFingers = (int)Math.Ceiling((double)totalFingers / 2);
            // Get the number of fingers that we need to swap hands
            int fingersToSwap = initialHand.fingers - halfFingers;

            if (fingersToSwap <= 0)
                return false;

            initialHand.fingers -= fingersToSwap;
            targetHand.fingers += fingersToSwap;

            if (previousTargetCount == 0 && targetHand.fingers > 0)
            {
                DeselectHand();
                SetHandOut(targetHand.handSide, false);
                OnRevivedHand?.Invoke(this, targetHand.fingers);
            }
        }
        else if (initialHand.fingers == targetHand.fingers)
        {
            if (targetHand.fingers + initialHand.fingers < maxFingers)
            {
                targetHand.fingers += initialHand.fingers;
                initialHand.fingers = 0;
                isMerge = true;
                SetHandOut(initialHand.handSide, true);
                OnHandDeactivated?.Invoke(this, initialHand.handSide);
            }
        }
        // initial side is smaller -> gives all it can to the target side
        else if (initialHand.fingers < targetHand.fingers)
        {
            if (targetHand.fingers + initialHand.fingers < maxFingers)
            {
                targetHand.fingers += initialHand.fingers;
                initialHand.fingers = 0;
                isMerge = true;

                SetHandOut(initialHand.handSide, true);
                OnHandDeactivated?.Invoke(this, initialHand.handSide);
            }
            else
                return false;
        }
        else
            return false;

        // animation
        Animator initialAnimator = initialHand.handSide == HandSide.Left ? leftHandAnimator : rightHandAnimator;
        Animator targetAnimator = targetHand.handSide == HandSide.Left ? leftHandAnimator : rightHandAnimator;
        PlayFingerAnimation(initialAnimator, previousInitialCount, initialHand.fingers);
        PlayFingerAnimation(targetAnimator, previousTargetCount, targetHand.fingers);
        
        PlayMergeAnimation(leftHandAnimator);
        PlayMergeAnimation(rightHandAnimator);

        if (isMerge)
            OnMergeHand?.Invoke(this, targetHand);
        else
            OnSplitHand?.Invoke(this, initialHand, targetHand);

        OnMoveCompleted?.Invoke(this);
        return true;
    }

    public void ReceiveAttack(Hand targetHand, int attackingFingerCount)
    {
        Assert.IsFalse(targetHand.handSide == HandSide.None,"targetSide == HandSide.None");
        Assert.IsTrue(attackingFingerCount > 0, "attackingFingerCount =< 0");

        // store previous fingers count
        int previousCount = targetHand.fingers;
        int rawTotal = previousCount + attackingFingerCount;
        int animCount = Mathf.Clamp(rawTotal, 0, maxFingers);

        // Play animation
        Animator targetAnimator = targetHand.handSide == HandSide.Left ? leftHandAnimator : rightHandAnimator;

        if (rawTotal >= maxFingers)
        {
            targetHand.fingers = 0;
            SetHandOut(targetHand.handSide, true);
            OnHandDeactivated?.Invoke(this, targetHand.handSide);
            PlayFingerAnimation(targetAnimator, previousCount, 0);
        }
        else
        {
            targetHand.fingers = rawTotal;
            PlayFingerAnimation(targetAnimator, previousCount, rawTotal);
        }
    }
    
    private void SetHandOut(HandSide side, bool isOut)
    {
        if (side == HandSide.Left) isLeftHandOut = isOut;
        else if (side == HandSide.Right) isRightHandOut = isOut;
    }

    public void DeselectHand()
    {
        if (currentHandSelected == null) return;

        if (currentHandSelected.handSide == HandSide.Left)
        {
            // leftHandAnimator.SetBool(isSelectedHash, false);
        }
        else if (currentHandSelected.handSide == HandSide.Right)
        {
            // rightHandAnimator.SetBool(isSelectedHash, false);
        }

        currentHandSelected = null;
    }
    
    public BoardState ToBoardState()
    {
        Assert.IsNotNull(opponent, "Opponent reference missing on ChopsticksPawn");
        return new BoardState(
            LeftFingers,
            RightFingers,
            opponent.LeftFingers,
            opponent.RightFingers,
            maxFingers
        );
    }

    public void PreviewMoveSelection(in ChopsticksMove move)
    {
        Hand fromHand = move.FromHand == 0 ? leftHand : rightHand;
        SelectHand(fromHand);
    }

    public void ExecuteMove(in ChopsticksMove move)
    {
        Hand fromHand = move.FromHand == 0 ? leftHand : rightHand;

        if (!move.IsSplit)
        {
            Hand targetHand = move.ToHand == 0 ? opponent.LeftHand : opponent.RightHand;
            AttackHand(targetHand, fromHand);
        }
        else
        {
            Hand targetHand = move.ToHand == 0 ? leftHand : rightHand;
            bool succeeded = SplitHand(targetHand, fromHand);
            Assert.IsTrue(succeeded, "AI attempted an illegal split move");
        }
    }

    private Coroutine leftAnimRoutine;
    private Coroutine rightAnimRoutine;

    private void PlayFingerAnimation(Animator animator, int previousCount, int newCount)
    {
        if (animator == null || previousCount == newCount)
            return;

        if (animator == leftHandAnimator && leftAnimRoutine != null)
        {
            StopCoroutine(leftAnimRoutine);
            leftAnimRoutine = null;
        }
        else if (animator == rightHandAnimator && rightAnimRoutine != null)
        {
            StopCoroutine(rightAnimRoutine);
            rightAnimRoutine = null;
        }

        // Play direct clip if it exists in the Animator (e.g. 5to1, 2to4)
        int directHash = Animator.StringToHash($"Finger Layer.{previousCount}to{newCount}");
        if (animator.HasState(0, directHash))
        {
            animator.CrossFade(directHash, 0.05f, 0, 0f);
            return;
        }

        if (animator == leftHandAnimator)
            leftAnimRoutine = StartCoroutine(StepFingerAnimationRoutine(animator, previousCount, newCount));
        else if (animator == rightHandAnimator)
            rightAnimRoutine = StartCoroutine(StepFingerAnimationRoutine(animator, previousCount, newCount));
    }

    private void PlayMergeAnimation(Animator animator)
    {
        Assert.IsTrue(animator != null);

        animator.CrossFade("Hand Layer.Merge", 0.05f, 1);
    }

    private void PlayAttackAnimation(Animator animator, Hand attackingHand, Hand defendingHand)
    {
        Assert.IsTrue(animator != null);
        
        animator.CrossFade("Hand Layer.Attack", 0.05f, 1);

        if (attackingHand.handSide != defendingHand.handSide)
        {
            
        }
        else
        {
            Quaternion originalLeftHand = leftHandObject.transform.rotation;
            Quaternion originalRightHand = rightHandObject.transform.rotation;
            switch (attackingHand.handSide)
            {
                case HandSide.Left:
                    leftHandObject.transform.LookAt(opponent.leftHandObject.transform);
                    break;
                case HandSide.Right:
                    rightHandObject.transform.LookAt(opponent.rightHandObject.transform);
                    break;
            }

            StartCoroutine(ReturnToOriginalPosition(originalLeftHand, originalRightHand));
        }
    }

    private IEnumerator ReturnToOriginalPosition(Quaternion leftOriginalTransform, Quaternion rightOriginalTransform)
    {
        yield return new WaitForSeconds(2f);
        
        leftHandObject.transform.rotation = leftOriginalTransform;
        rightHandObject.transform.rotation = rightOriginalTransform;
    }

   private IEnumerator StepFingerAnimationRoutine(Animator animator, int currentCount, int targetCount)
    {
        const float crossFadeDuration = 0.05f;

        // Knockout from an attack (targetCount == 0 while currently > 0): climb to 4, then play 4to0
        bool isKnockout = targetCount == 0 && currentCount > 0;
        int climbTarget = isKnockout ? maxFingers - 1 : targetCount;

        // If we need to go down (e.g. 4->2 or 2->1) or open from 0 (0->1/0->2) and lack downward/0to1 clips,
        // reset to 1 via 5to1 first so we can climb upward using existing clips.
        if (!isKnockout && (climbTarget < currentCount || currentCount == 0))
        {
            int directCheck = Animator.StringToHash($"Finger Layer.{currentCount}to{climbTarget}");
            if (!animator.HasState(0, directCheck))
            {
                int resetHash = Animator.StringToHash($"Finger Layer.{maxFingers}to1");
                if (animator.HasState(0, resetHash))
                {
                    animator.CrossFade(resetHash, crossFadeDuration, 0, 0f);
                    yield return null;

                    AnimatorStateInfo resetInfo = animator.IsInTransition(0)
                        ? animator.GetNextAnimatorStateInfo(0)
                        : animator.GetCurrentAnimatorStateInfo(0);

                    float resetWait = resetInfo.length - crossFadeDuration;
                    if (resetWait > 0f) yield return new WaitForSeconds(resetWait);

                    currentCount = 1;
                }
            }
        }

        int step = climbTarget > currentCount ? 1 : -1;

        while (currentCount != climbTarget)
        {
            int nextCount = currentCount + step;
            int stateHash = Animator.StringToHash($"Finger Layer.{currentCount}to{nextCount}");

            if (!animator.HasState(0, stateHash))
            {
                Debug.Log($"missing anim: {currentCount}to{nextCount}");
                yield break;
            }

            animator.CrossFade(stateHash, crossFadeDuration, 0, 0f);
            yield return null;

            AnimatorStateInfo stateInfo = animator.IsInTransition(0)
                ? animator.GetNextAnimatorStateInfo(0)
                : animator.GetCurrentAnimatorStateInfo(0);

            float waitTime = stateInfo.length - crossFadeDuration;
            if (waitTime > 0f) yield return new WaitForSeconds(waitTime);

            currentCount = nextCount;
        }

        if (isKnockout)
        {
            int knockoutHash = Animator.StringToHash("Finger Layer.4to0");
            if (animator.HasState(0, knockoutHash))
                animator.CrossFade(knockoutHash, crossFadeDuration, 0, 0f);
        }
    }
}
