using System;
using UnityEngine;

public readonly struct ChopsticksMove
{
    public readonly bool IsSplit;
    public readonly byte FromHand; // 0 = Left, 1 = Right
    public readonly byte ToHand;   // Tap: 0 = OppLeft, 1 = OppRight | Split: 0 = SelfLeft, 1 = SelfRight

    public ChopsticksMove(bool isSplit, byte fromHand, byte toHand)
    {
        IsSplit = isSplit;
        FromHand = fromHand;
        ToHand = toHand;
    }
}

public readonly struct BoardState
{
    public readonly byte AILeft;
    public readonly byte AIRight;
    public readonly byte PlayerLeft;
    public readonly byte PlayerRight;
    public static byte MaxFingers;

    public BoardState(int aiL, int aiR, int plL, int plR, int maxFingers = 5)
    {
        AILeft = (byte)aiL;
        AIRight = (byte)aiR;
        PlayerLeft = (byte)plL;
        PlayerRight = (byte)plR;
        MaxFingers = (byte)maxFingers;
    }
    
    public bool IsAIOut => AILeft == 0 && AIRight == 0;
    public bool IsPlayerOut => PlayerLeft == 0 && PlayerRight == 0;
    public bool IsTerminal => IsAIOut || IsPlayerOut;

    public int AIAliveHands => (AILeft > 0 ? 1 : 0) + (AIRight > 0 ? 1 : 0);
    public int PlayerAliveHands => (PlayerLeft > 0 ? 1 : 0) + (PlayerRight > 0 ? 1 : 0);

    public int GetLegalMoves(Span<ChopsticksMove> buffer, bool isAITurn)
    {
        int count = 0;
        byte selfL = isAITurn ? AILeft : PlayerLeft;
        byte selfR = isAITurn ? AIRight : PlayerRight;
        byte oppL = isAITurn ? PlayerLeft : AILeft;
        byte oppR = isAITurn ? PlayerRight : AIRight;

        // 1. Legal Attacks
        if (selfL > 0)
        {
            if (oppL > 0) buffer[count++] = new ChopsticksMove(false, 0, 0);
            if (oppR > 0) buffer[count++] = new ChopsticksMove(false, 0, 1);
        }
        if (selfR > 0)
        {
            if (oppL > 0) buffer[count++] = new ChopsticksMove(false, 1, 0);
            if (oppR > 0) buffer[count++] = new ChopsticksMove(false, 1, 1);
        }

        // 2. Legal Splits (mirrors ChopsticksPawn.SplitHand rules)
        if (IsValidSplit(selfL, selfR))
        {
            Debug.Log($"Valid split true for {selfL} -> {selfR}");
            buffer[count++] = new ChopsticksMove(true, 0, 1); // Left -> Right
        }

        if (IsValidSplit(selfR, selfL))
        {
            Debug.Log($"Valid split true for {selfR} -> {selfL}");
            buffer[count++] = new ChopsticksMove(true, 1, 0); // Right -> Left
        }

        return count;
    }

    public static bool IsValidSplit(int initial, int target)
    {
        Debug.Log($"initial: {initial}, target: {target}");
        if (initial == 0 || initial == target) return false;
        if (initial > target) return (initial - target) > 1;
        var result = (initial + target) < MaxFingers;
        Debug.Log($"Isvalid split: {result} ( {initial}, + {target}, < {MaxFingers}) )");
        return result;
    }
    

    public BoardState ApplyMove(in ChopsticksMove move, bool isAITurn)
    {
        int aiL = AILeft, aiR = AIRight, plL = PlayerLeft, plR = PlayerRight;

        if (!move.IsSplit)
        {
            int atk = isAITurn
                ? (move.FromHand == 0 ? aiL : aiR)
                : (move.FromHand == 0 ? plL : plR);

            if (isAITurn)
            {
                if (move.ToHand == 0) plL = plL + atk >= MaxFingers ? 0 : plL + atk;
                else plR = plR + atk >= MaxFingers ? 0 : plR + atk;
            }
            else
            {
                if (move.ToHand == 0) aiL = aiL + atk >= MaxFingers ? 0 : aiL + atk;
                else aiR = aiR + atk >= MaxFingers ? 0 : aiR + atk;
            }
        }
        else
        {
            if (isAITurn) ApplySplit(ref aiL, ref aiR, move.FromHand == 0);
            else ApplySplit(ref plL, ref plR, move.FromHand == 0);
        }

        return new BoardState(aiL, aiR, plL, plR, MaxFingers);
    }

    private static void ApplySplit(ref int left, ref int right, bool leftIsInitial)
    {
        ref int initial = ref (leftIsInitial ? ref left : ref right);
        ref int target = ref (leftIsInitial ? ref right : ref left);

        if (initial > target)
        {
            int total = initial + target;
            int half = (total + 1) / 2;
            int swap = initial - half;
            initial -= swap;
            target += swap;
        }
        else if (initial < target)
        {
            target += initial;
            initial = 0;
        }
    }
}