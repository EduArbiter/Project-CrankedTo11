using System;
using UnityEngine;
using UnityEngine.Assertions;

public class ChopsticksPawn : MonoBehaviour
{
    [Header("Settings")] 
    [SerializeField] private int startingFingers = 1;
    [SerializeField] private int maxFingers = 5;

    [Header("References")] 
    [SerializeField] private GameObject leftHandObject;
    [SerializeField] private GameObject rightHandObject;
    [SerializeField] private Animator leftHandAnimator;
    [SerializeField] private Animator rightHandAnimator;

    [SerializeField] private ChopsticksPawn opponent;
    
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
            OnMyTurn?.Invoke(this);
        }
    }

    public bool IsLeftHandOut => isLeftHandOut;
    public bool IsRightHandOut => isRightHandOut;

    public Hand currentHandSelected;

    // Provides self reference and what hand was deactivated
    public Action<ChopsticksPawn, HandSide> OnHandDeactivated;
    // Provides self reference, the attacking hand and defending hand
    public Action<ChopsticksPawn, Hand, Hand> OnAttackedHand;
    // Provides self reference and the new total fingers per-hand
    public Action<ChopsticksPawn, Hand, Hand> OnSplitHand;
    // Provides self reference and the hand we combined into
    public Action<ChopsticksPawn, Hand> OnMergeHand;
    // Provides self reference and the new total fingers per-hand
    public Action<ChopsticksPawn, int> OnRevivedHand;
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

    public struct Hand
    {
        public HandSide handSide;
        public int fingers;
    }

    private void Awake()
    {
        // initialize hand 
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
        
        if (currentHandSelected.handSide != HandSide.None)
        {
            AttackHand(hand, currentHandSelected);
        }
        
        currentHandSelected = hand;
    }

    public void AttackHand(Hand targetHand, Hand attackingHand)
    {
        Assert.IsTrue(isMyTurn);
        
        opponent.ReceiveAttack(targetHand, attackingHand.fingers);
        
        //DeselectHand(); // Will be called by attack animation at the end
        
        OnAttackedHand?.Invoke(this, targetHand, attackingHand);
        OnMoveCompleted?.Invoke(this);
    }

    public bool SplitHand(Hand targetHand, Hand initialHand)
    {
        Assert.IsTrue(isMyTurn);
        Assert.IsTrue(initialHand.handSide != HandSide.None);

        // store previous count (for animation)
        int previousInitialCount = initialHand.fingers;
        int previousTargetCount = targetHand.fingers;

        // initial side is bigger -> split and initial side stays the larger side
        if (initialHand.fingers > targetHand.fingers)
        {
            // Get the total fingers on both hands
            int totalFingers = initialHand.fingers + targetHand.fingers;
            // Get half, rounded up, of the totalFingers
            int halfFingers = (int)Math.Ceiling((double)totalFingers / 2);
            // Get the number of fingers that we need to swap hands
            int fingersToSwap = initialHand.fingers - halfFingers;

            initialHand.fingers -= fingersToSwap;
            targetHand.fingers += fingersToSwap;
            
            OnSplitHand?.Invoke(this, initialHand, targetHand);
        }
        // initial side is smaller -> gives all it can to the target side
        else if (initialHand.fingers < targetHand.fingers)
        {
            if (targetHand.fingers + initialHand.fingers < 5)
            {
                targetHand.fingers += initialHand.fingers;
                initialHand.fingers = 0;

                OnMergeHand?.Invoke(this, targetHand);
            }
            else
                return false;
        }

        // animation
        Animator initialAnimator = initialHand.handSide == HandSide.Left ? leftHandAnimator : rightHandAnimator;
        Animator targetAnimator = targetHand.handSide == HandSide.Left ? leftHandAnimator : rightHandAnimator;
        PlayFingerAnimation(initialAnimator, previousInitialCount, initialHand.fingers);
        PlayFingerAnimation(targetAnimator, previousTargetCount, targetHand.fingers);
        
        OnMoveCompleted?.Invoke(this);
        return true;
    }

    public void ReceiveAttack(Hand targetHand, int attackingFingerCount)
    {
        Assert.IsFalse(targetHand.handSide == HandSide.None,"targetSide == HandSide.None");
        Assert.IsTrue(attackingFingerCount > 0, "attackingFingerCount > 0");

        // store previous fingers count
        int previousCount = targetHand.fingers;

            targetHand.fingers += attackingFingerCount;
            targetHand.fingers = Mathf.Clamp(targetHand.fingers, 0, maxFingers);

        // play animation
        if (targetHand.handSide == HandSide.Left)
        {
            PlayFingerAnimation(leftHandAnimator, previousCount, targetHand.fingers);
        }
        else if (targetHand.handSide == HandSide.Right)
        {
            PlayFingerAnimation(rightHandAnimator, previousCount, targetHand.fingers);
        }
    }

    public void DeselectHand()
    {
        if (currentHandSelected.handSide == HandSide.Left)
        {
            // leftHandAnimator.SetBool(isSelectedHash, false);
        }
        else if (currentHandSelected.handSide == HandSide.Right)
        {
            // rightHandAnimator.SetBool(isSelectedHash, false);
        }
        currentHandSelected.handSide =  HandSide.None;
        currentHandSelected.fingers = 0;
    }

    private void PlayFingerAnimation(Animator animator, int previousCount, int newCount)
    {
        if (previousCount == newCount)
            return;

        int stateHash = Animator.StringToHash( $"Base Layer.{previousCount}to{newCount}");

        if (!animator.HasState(0, stateHash))
        {
            Debug.Log( $"missing anim: {previousCount}to{newCount}");

            return;
        }

        animator.CrossFade(stateHash, 0.05f, 0, 0f);
    }
}
