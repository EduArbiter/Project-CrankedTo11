using UnityEngine;

[CreateAssetMenu(fileName = "AIDifficultyProfile", menuName = "Chopsticks/AI Difficulty Profile")]
public sealed class AIDifficultyProfile : ScriptableObject
{
    [Header("Tactical Depth")]
    [Tooltip("1 = Greedy immediate taps, 2 = Sees player's direct reply, 4+ = Spots multi-turn traps.")]
    [Range(1, 6)]
    public int lookaheadDepth = 2;

    [Header("Personality & Risk")]
    [Tooltip("0 = Purely tries to win, 1 = Prioritises crowd-pleasing risks over safety.")]
    [Range(0f, 1f)]
    public float showmanshipWeight = 0.5f;

    [Tooltip("0 = Always picks optimal calculated move, 1 = High chance of picking 2nd/3rd best move.")]
    [Range(0f, 1f)]
    public float decisionNoise = 0.15f;

    [Header("Survival Override")]
    [Tooltip("Danger level (0-1) at which the AI abandons showboating to lock into survival mode.")]
    [Range(0f, 1f)]
    public float panicThreshold = 0.75f;

    /// <summary>
    /// Computes how close the AI is to losing (0 = chillin, 1 = one tap from death) and checks panic override.
    /// </summary>
    public bool IsPanicking(in BoardState state)
    {
        if (state.AIAliveHands == 2) return false;

        int survivingFingers = state.AILeft + state.AIRight;
        bool playerHasLethal =
            (state.PlayerLeft > 0 && survivingFingers + state.PlayerLeft >= BoardState.MaxFingers) ||
            (state.PlayerRight > 0 && survivingFingers + state.PlayerRight >= BoardState.MaxFingers);

        float dangerLevel = playerHasLethal ? 1.0f : 0.65f;
        return dangerLevel >= panicThreshold;
    }
}