using System;
using System.Collections;
using UnityEngine;

public class TurnManager : MonoBehaviour
{
    [Header("Player and Enemy Pawns")] 
    [SerializeField] private ChopsticksPawn player;
    [SerializeField] private ChopsticksPawn opponent;

    [Header("Readonly - For debugging")]
    [SerializeField] private bool playersTurn;
    [SerializeField] private bool isGameOver = false;

    
    public Action<bool> OnEndGame;

    private void Start()
    {
        playersTurn = true;
        TurnOrder();
    }

    void TurnOrder()
    {
        if (isGameOver)
        {
            OnEndGame.Invoke(playersTurn);
            return;
        }
        TakeTurn(playersTurn ? player : opponent);
    }

    void TakeTurn(ChopsticksPawn pawn)
    {
        pawn.IsMyTurn = true;
        pawn.OnMoveCompleted += CompletedAction;
    }

    void CompletedAction(ChopsticksPawn pawn)
    {
        // Did they win from this turn?
        if (pawn.Opponent.IsBothHandsOut)
        {
            isGameOver = true;
        }
        else
        {
            playersTurn = !playersTurn;
        }
        pawn.IsMyTurn = false;
        pawn.OnMoveCompleted -= CompletedAction;
        StartCoroutine(WaitSecondsBetweenTurns(2.5f));
    }

    IEnumerator WaitSecondsBetweenTurns(float seconds)
    {
        yield return new WaitForSeconds(seconds);

        TurnOrder();
    }

}
