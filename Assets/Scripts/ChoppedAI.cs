using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Assertions;

[RequireComponent(typeof(ChopsticksPawn))]
public sealed class ChoppedAI : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private AIDifficultyProfile difficultyProfile;
    [SerializeField] private float pauseBetweenActions = 1.0f;

    [Header("References")]
    [SerializeField] private ChopsticksPawn pawn;
    [SerializeField] private RatingManager ratingManager;

    private ChopsticksPawn playerPawn;
    private WaitForSeconds pause;

    private void Awake()
    {
        Assert.IsNotNull(pawn, "ChopsticksPawn reference missing on ChoppedAI");
        Assert.IsNotNull(difficultyProfile, "AIDifficultyProfile missing on ChoppedAI");

        pawn.OnMyTurn += OnTurnStart;
        pause = new WaitForSeconds(pauseBetweenActions);
    }

    private void OnDestroy()
    {
        pawn.OnMyTurn -= OnTurnStart;
    }

    private void OnTurnStart(ChopsticksPawn activePawn)
    {
        if (pawn.IsBothHandsOut)
        {
            Debug.LogWarning($"[{GetType()}] ({gameObject.name}) Both hands out, with on turn start still firing");
            return;
        }

        if (!playerPawn)
        {
            playerPawn = pawn.Opponent;
            Assert.IsNotNull(playerPawn, "PlayerPawn is null");
        }

        BoardState currentState = pawn.ToBoardState();
        ChopsticksMove bestMove = ChooseBestMove(in currentState);

        StartCoroutine(ExecuteMoveRoutine(bestMove));
    }

    private ChopsticksMove ChooseBestMove(in BoardState rootState)
    {
        Span<ChopsticksMove> moves = stackalloc ChopsticksMove[6];
        int moveCount = rootState.GetLegalMoves(moves, isAITurn: true);

        float activeShowmanship = difficultyProfile.IsPanicking(in rootState)
            ? 0f
            : difficultyProfile.showmanshipWeight;

        float bestScore = float.NegativeInfinity;
        ChopsticksMove bestMove = moves[0];

        for (int i = 0; i < moveCount; i++)
        {
            ChopsticksMove candidate = moves[i];
            BoardState nextState = rootState.ApplyMove(in candidate, isAITurn: true);

            // Tactical survival & lethal lookahead
            float tacticalScore = Minimax(
                in nextState,
                depth: difficultyProfile.lookaheadDepth - 1,
                alpha: float.NegativeInfinity,
                beta: float.PositiveInfinity,
                isMaximisingAI: false
            );

            // Rating delta from RatingManager's exact formula
            float ratingDelta = EvaluateMoveRating(in rootState, in nextState, in candidate);

            // Controlled decision noise for lower difficulty profiles
            float noise = difficultyProfile.decisionNoise > 0f
                ? UnityEngine.Random.Range(-1f, 1f) * (difficultyProfile.decisionNoise * 40f)
                : 0f;

            float totalUtility =
                Mathf.Lerp(tacticalScore, ratingDelta * 3f, activeShowmanship) + noise;

            if (totalUtility > bestScore)
            {
                bestScore = totalUtility;
                bestMove = candidate;
            }
        }

        return bestMove;
    }

    private float EvaluateMoveRating(in BoardState before, in BoardState after, in ChopsticksMove move)
    {
        RatingManager.ActionTaken action;

        if (!move.IsSplit)
        {
            action = RatingManager.ActionTaken.Attacked;
        }
        else
        {
            // Consolidating (initial < target) drops AIAliveHands from 2 to 1 -> Merged
            action = after.AIAliveHands < before.AIAliveHands
                ? RatingManager.ActionTaken.Merged
                : RatingManager.ActionTaken.Split;
        }

        if (ratingManager != null)
            return ratingManager.QueryRatingChange(after.AILeft, after.AIRight, action);

        // Fallback matching RatingManager's formula if reference is unassigned
        int mod = action == RatingManager.ActionTaken.Attacked ? 2 : (action == RatingManager.ActionTaken.Merged ? 1 : -10);
        int l = ((after.AILeft * 2) - 3) * Math.Abs((after.AILeft * 2) - 3);
        int r = ((after.AIRight * 2) - 3) * Math.Abs((after.AIRight * 2) - 3);
        return mod + l + r;
    }

    private float Minimax(in BoardState state, int depth, float alpha, float beta, bool isMaximisingAI)
    {
        if (state.IsTerminal || depth <= 0)
            return EvaluateBoardTactically(in state, depth);

        Span<ChopsticksMove> moves = stackalloc ChopsticksMove[6];
        int moveCount = state.GetLegalMoves(moves, isMaximisingAI);

        if (isMaximisingAI)
        {
            float maxEval = float.NegativeInfinity;
            for (int i = 0; i < moveCount; i++)
            {
                BoardState child = state.ApplyMove(in moves[i], isAITurn: true);
                float eval = Minimax(in child, depth - 1, alpha, beta, false);
                maxEval = Mathf.Max(maxEval, eval);
                alpha = Mathf.Max(alpha, eval);
                if (beta <= alpha) break;
            }
            return maxEval;
        }
        else
        {
            float minEval = float.PositiveInfinity;
            for (int i = 0; i < moveCount; i++)
            {
                BoardState child = state.ApplyMove(in moves[i], isAITurn: false);
                float eval = Minimax(in child, depth - 1, alpha, beta, true);
                minEval = Mathf.Min(minEval, eval);
                beta = Mathf.Min(beta, eval);
                if (beta <= alpha) break;
            }
            return minEval;
        }
    }

    private static float EvaluateBoardTactically(in BoardState state, int remainingDepth)
    {
        if (state.IsPlayerOut) return 1000f + remainingDepth * 10f;
        if (state.IsAIOut) return -1000f - remainingDepth * 10f;

        float handAdvantage = (state.AIAliveHands - state.PlayerAliveHands) * 50f;
        float fingerAdvantage = ((state.AILeft + state.AIRight) - (state.PlayerLeft + state.PlayerRight)) * 5f;
        return handAdvantage + fingerAdvantage;
    }

    private IEnumerator ExecuteMoveRoutine(ChopsticksMove move)
    {
        pawn.PreviewMoveSelection(in move);
        yield return pause;
        pawn.ExecuteMove(in move);
    }
}