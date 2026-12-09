using System;
using UnityEngine;
using UnityEngine.Assertions;

public class ChopsticksPawn : MonoBehaviour
{

    [Header("Settings")] 
    [SerializeField] private int startingFingers = 1;
    [SerializeField] private int maxFingers = 5;

    [Header("References")] 
    [SerializeField] private GameObject leftHand;
    [SerializeField] private GameObject rightHand;
    [SerializeField] private Animator leftHandAnimator;
    [SerializeField] private Animator rightHandAnimator;

    [SerializeField] private ChopsticksPawn opponent;
    
    [Header("Readonly - For Debugging")]
    [SerializeField] private int leftFingers;
    [SerializeField] private int rightFingers;

    [SerializeField] private bool isLeftHandOut = false;
    [SerializeField] private bool isRightHandOut = false;

    // Data exposed for visuals and the AI decision-making
    public int LeftFingers => leftFingers;
    public int RightFingers => rightFingers;

    public bool IsLeftHandOut => isLeftHandOut;
    public bool IsRightHandOut => isRightHandOut;
    
    public HandSide currentHandSelected =  HandSide.None;

    public bool isMyTurn = false;

    // Provides self reference and what hand was deactivated
    public Action<ChopsticksPawn, HandSide> OnHandDeactivated;
    // Provides self reference, what side it attacked, and the attacking finger count
    public Action<ChopsticksPawn, HandSide, int> OnAttackedHand;
    // Provides self reference and the new total fingers per-hand
    public Action<ChopsticksPawn, int> OnSplitHand;
    // Provides self reference and the new total fingers per-hand
    public Action<ChopsticksPawn, int> OnRevivedHand;
    // Tells external scripts when it is this pawn's turn to act
    public Action<ChopsticksPawn> OnMyTurn;
    // Tells external scripts when this pawn has taken its action
    public Action<ChopsticksPawn> OnMoveCompleted; 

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
        
        leftFingers = rightFingers = startingFingers;
        isLeftHandOut = isRightHandOut = false;
        
    }

    public enum HandSide
    {
        None,
        Left,
        Right
    }
    
    public void SelectHand(HandSide handSide)
    {
        Assert.IsTrue(isMyTurn);
        
        if (currentHandSelected != HandSide.None)
        {
            AttackHand(handSide, currentHandSelected);
        }
        
        currentHandSelected = handSide;
    }

    public void AttackHand(HandSide targetSide, HandSide attackingSide)
    {
        Assert.IsTrue(isMyTurn);
        
        int attackingFingerCount = 0;

        if (attackingSide == HandSide.Left)
        {
            attackingFingerCount = leftFingers;
        }
        else if (attackingSide == HandSide.Right)
        {
            attackingFingerCount = rightFingers;
        }
        
        opponent.ReceiveAttack(targetSide, attackingFingerCount);
        
        //DeselectHand(); // Will be called by attack animation at the end
        
        OnAttackedHand?.Invoke(this, targetSide, attackingFingerCount);
        OnMoveCompleted?.Invoke(this);
    }

    public void ReceiveAttack(HandSide targetSide, int attackingFingerCount)
    {
        Assert.IsFalse(targetSide == HandSide.None,"targetSide == HandSide.None");
        Assert.IsTrue(attackingFingerCount > 0, "attackingFingerCount > 0");

        if (targetSide == HandSide.Left)
        {
            leftFingers += attackingFingerCount;
            leftFingers = Mathf.Clamp(leftFingers, 0, maxFingers);
        }
        else if (targetSide == HandSide.Right)
        {
            rightFingers += attackingFingerCount;
            rightFingers = Mathf.Clamp(rightFingers, 0, maxFingers);
        }
    }

    public void DeselectHand()
    {
        if (currentHandSelected == HandSide.Left)
        {
            // leftHandAnimator.SetBool(isSelectedHash, false);
        }
        else if (currentHandSelected == HandSide.Right)
        {
            // rightHandAnimator.SetBool(isSelectedHash, false);
        }
        currentHandSelected =  HandSide.None;
    }

    
}
