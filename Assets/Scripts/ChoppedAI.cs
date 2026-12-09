
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Assertions;

[RequireComponent(typeof(ChopsticksPawn))]
public sealed class ChoppedAI : MonoBehaviour
{

    [Header("Settings")] 
    [SerializeField] private float pauseBetweenActions = 1.0f;
    [Header("References")] 
    [SerializeField] private ChopsticksPawn pawn;

    private ChopsticksPawn playerPawn;

    // AI goals in ascending order of importance
    private enum Goal
    {
        MaximiseScore = 1,
        Survive = 2,
        DefeatPlayer = 3
    }
    
    Goal currentGoal = Goal.DefeatPlayer;

    private void Awake()
    {
        pawn.OnMyTurn += OnTurnStart;
        pause = new WaitForSeconds(pauseBetweenActions);
    }

    private void OnDestroy()
    {
        pawn.OnMyTurn -= OnTurnStart;
    }

    Goal SimpleDetermineGoal()
    {
        return Goal.DefeatPlayer;
    }
    
    Goal DetermineGoal()
    {
        return SimpleDetermineGoal();

        // Determine risk vs crowd factor reward
    }

    private static WaitForSeconds pause;
    private IEnumerator AttackPlayerRoutine()
    {
        
        ChopsticksPawn.Hand selfHighestFingerHand = pawn.RightHand.fingers > pawn.LeftHand.fingers ? pawn.RightHand : pawn.LeftHand;
        
        Debug.Log($"AI chose self hand: {selfHighestFingerHand} with {selfHighestFingerHand.fingers} fingers");
                
        pawn.SelectHand(selfHighestFingerHand);

        yield return pause;
        
        ChopsticksPawn.Hand oppHighestFingerHand = playerPawn.RightHand.fingers > playerPawn.LeftHand.fingers ? playerPawn.RightHand : playerPawn.LeftHand;
        
        Debug.Log($"AI chose opponent hand: {selfHighestFingerHand} with {selfHighestFingerHand.fingers} fingers");
        
        pawn.SelectHand(oppHighestFingerHand);
    }

    private void OnTurnStart(ChopsticksPawn pawn)
    {
        if (pawn.IsLeftHandOut && pawn.IsRightHandOut)
        {
            Debug.LogWarning($"[{GetType()}] ({gameObject.name}) Both hands out, with on turn start till firing");
            return;
        }
        if (!playerPawn)
        {
            playerPawn = pawn.Opponent;
            Assert.IsNotNull(playerPawn, "PlayerPawn is null");
        }

        currentGoal = DetermineGoal();

        switch (currentGoal)
        {
            case Goal.MaximiseScore:
                break;
            case Goal.Survive:
                break;
            case Goal.DefeatPlayer:
                StartCoroutine(AttackPlayerRoutine());
                break;
            default:
                break;   
        }

    }
}
