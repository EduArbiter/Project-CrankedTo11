using System;
using PawnType = RatingManager.PawnType;
using UnityEngine;

public class CrowdManager : MonoBehaviour
{
    [Header("Crowd Animators")] 
    [SerializeField] private Animator playerCrowdAnimator;
    [SerializeField] private Animator opponentCrowdAnimator;
    
    public float PlayerFavour { get; private set; } = 0;
    public float OpponentFavour {get; private set;} = 0;

    private void Start()
    {
        RatingManager.OnRatingUpdate += UpdateCrowds;
    }

    private void UpdateCrowds(PawnType pawnType, int rating, int ratingChange)
    {
        switch (pawnType)
        {
            case PawnType.Player:
                AnimateCrowds(playerCrowdAnimator, ratingChange);
                break;
            case PawnType.Opponent:
                AnimateCrowds(opponentCrowdAnimator, ratingChange);
                break;
        }
    }

    private void AnimateCrowds(Animator animator, int ratingChange)
    {
        if (ratingChange > 7)
            animator.enabled = true;
        else if (ratingChange < 4)
            animator.enabled = false;
    }
}
