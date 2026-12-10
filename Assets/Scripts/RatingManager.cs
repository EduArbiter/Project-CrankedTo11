using System;
using UnityEngine;
using UnityEngine.Assertions;
using Hand = ChopsticksPawn.Hand;

public class RatingManager : MonoBehaviour
{
    [Header("Player and Enemy Pawns")] 
    [SerializeField] private ChopsticksPawn player;
    [SerializeField] private ChopsticksPawn opponent;

    [Header("Player and Enemy Ratings")] 
    [SerializeField] private PawnRating playerRating;
    [SerializeField] private PawnRating opponentRating;

    [Header("Rating Modifiers")] 
    [SerializeField] private const int Attacked = 2;
    [SerializeField] private const int Merged = 1;
    [SerializeField] private const int Split = -10;

    private struct PawnRating
    {
        public ChopsticksPawn pawn;
        public int rating;
        public ActionTaken lastActionTaken;
    }

    public enum ActionTaken
    {
        Merged,
        Split,
        Attacked
    }

    private void Start()
    {
        player.OnAttackedHand += PawnAttacked;
        player.OnMergeHand += PawnMerged;
        player.OnSplitHand += PawnSplit;
        player.OnMoveCompleted += PawnCompletedTurn;
        
        opponent.OnAttackedHand += PawnAttacked;
        opponent.OnMergeHand += PawnMerged;
        opponent.OnSplitHand += PawnSplit;
        opponent.OnMoveCompleted += PawnCompletedTurn;
    }

    private void CalculateTurnRating(PawnRating pawnRating)
    {
        int ratingChange = CalculateRatingChange(pawnRating.pawn, pawnRating.lastActionTaken);

        pawnRating.rating += ratingChange;
    }
    
    private int CalculateRatingChange(ChopsticksPawn pawn, ActionTaken action)
    {
        int ratingChange = 0;

        switch (action)
        {
            case ActionTaken.Attacked:
                ratingChange += Attacked;
                break;
            
            case ActionTaken.Merged:
                ratingChange += Merged;
                break;
            
            case ActionTaken.Split:
                ratingChange += Split;
                break;
        }

        // Make up some formula that rewards high finger counts and punishes low ones
        int leftHandChange = ((pawn.LeftFingers * 2) - 4) * Math.Abs((pawn.LeftFingers * 2) - 4);
        int rightHandChange = ((pawn.RightFingers * 2) - 4) * Math.Abs((pawn.RightFingers * 2) - 4);

        ratingChange += leftHandChange + rightHandChange;

        return ratingChange;
    }
    
    public int QueryRatingChange(ChopsticksPawn pawn, ActionTaken action)
    {
        return CalculateRatingChange(pawn, action);
    }

    private void PawnAttacked(ChopsticksPawn pawn, Hand attackerHand, Hand defenderHand)
    {
        SetActionTaken(pawn, ActionTaken.Attacked);
    }

    private void PawnSplit(ChopsticksPawn pawn, Hand leftHand, Hand rightHand)
    {
        SetActionTaken(pawn, ActionTaken.Split);
    }

    private void PawnMerged(ChopsticksPawn pawn, Hand mergedHand)
    {
        SetActionTaken(pawn, ActionTaken.Merged);
    }

    private void PawnCompletedTurn(ChopsticksPawn pawn)
    {
        Assert.IsTrue(pawn == player || pawn == opponent);

        if (pawn == player)
        {
            CalculateTurnRating(playerRating);
        }
        else
        {
            CalculateTurnRating(opponentRating);
        }
    }

    private void SetActionTaken(ChopsticksPawn pawn, ActionTaken action)
    {
        Assert.IsTrue(pawn == player || pawn == opponent);

        if (pawn == player)
        {
            playerRating.lastActionTaken = action;
        }
        else
        {
            opponentRating.lastActionTaken = action;
        }
    }
}
