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
    [SerializeField] private int Attacked = 2;
    [SerializeField] private int Merged = 1;
    [SerializeField] private int Split = -10;
    
    public int GetRating(bool forPlayer) => 
        forPlayer ? playerRating.rating 
            : opponentRating.rating; 
    
    public static event Action<PawnType, int, int> OnRatingUpdate;

    [Serializable]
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

    public enum PawnType
    {
        Player,
        Opponent
    }

    private void Start()
    {
        playerRating.pawn = player;
        opponentRating.pawn = opponent;
        
        player.OnAttackedHand += PawnAttacked;
        player.OnMergeHand += PawnMerged;
        player.OnSplitHand += PawnSplit;
        player.OnMoveCompleted += PawnCompletedTurn;
        
        opponent.OnAttackedHand += PawnAttacked;
        opponent.OnMergeHand += PawnMerged;
        opponent.OnSplitHand += PawnSplit;
        opponent.OnMoveCompleted += PawnCompletedTurn;
    }

    private int CalculateTurnRating(ref PawnRating pawnRating)
    {
        int ratingChange = CalculateRatingChange(pawnRating.pawn, pawnRating.lastActionTaken);

        pawnRating.rating += ratingChange;

        return ratingChange;
    }
    
    private int CalculateRatingChange(ChopsticksPawn pawn, ActionTaken action)
    {
        return CalculateRatingChange(pawn.LeftFingers, pawn.RightFingers, action);
    }

    private int CalculateRatingChange(int leftFingers, int rightFingers, ActionTaken action)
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
        int leftHandChange = 0;
        int rightHandChange = 0;
        
        if(leftFingers > 0)
            leftHandChange = ((leftFingers * 2) - 3) * Math.Abs((leftFingers * 2) - 3);
        if(rightFingers > 0)
            rightHandChange = ((rightFingers * 2) - 3) * Math.Abs((rightFingers * 2) - 3);

        ratingChange += leftHandChange + rightHandChange;

        return ratingChange;
    }
    
    public int QueryRatingChange(ChopsticksPawn pawn, ActionTaken action)
    {
        return CalculateRatingChange(pawn, action);
    }

    public int QueryRatingChange(int leftFingers, int rightFingers, ActionTaken action)
    {
        return CalculateRatingChange(leftFingers, rightFingers, action);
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
            int ratingChange = CalculateTurnRating(ref playerRating);
            OnRatingUpdate?.Invoke(PawnType.Player, playerRating.rating, ratingChange);
        }
        else
        {
            int ratingChange = CalculateTurnRating(ref opponentRating);
            OnRatingUpdate?.Invoke(PawnType.Opponent, opponentRating.rating, ratingChange);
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
