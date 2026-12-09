using UnityEngine;
using UnityEngine.InputSystem;
using HandSide = ChopsticksPawn.HandSide;
using HighlightState = HandHighlight.HighlightState;


public class PlayerController : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private ChopsticksPawn chopsticksPawn;

    [Header("Hand Targets")]
    [SerializeField] private HandTarget[] handTargets;

    private HandTarget hoveredHand;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
        if(chopsticksPawn.IsMyTurn)
        {
            if (Keyboard.current.aKey.wasPressedThisFrame)
            {
                SelectHand(chopsticksPawn.LeftHand);
            }

            if (Keyboard.current.dKey.wasPressedThisFrame)
            {
                SelectHand(chopsticksPawn.RightHand);
            }

            HandleMouseOver();

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                HandleMouseClick();
            }
        }
        else
        {
            hoveredHand = null;
        }

        UpdateHighlights();
    }


    private void SelectHand(ChopsticksPawn.Hand hand)
    {
        if (!chopsticksPawn.IsMyTurn) return;
        if (hand.fingers <= 0) return;

        chopsticksPawn.DeselectHand();
        chopsticksPawn.SelectHand(hand);

        Debug.Log("Selected: " + hand.handSide);
    }

    private void HandleMouseClick()
    {
        if (chopsticksPawn.currentHandSelected.handSide == HandSide.None)
        {
            Debug.Log("No hand selected");
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 2f);

        if (!Physics.Raycast(ray, out RaycastHit hit))
            return;

        // check if it's hand (need to attach the component)
        if (!hit.collider.TryGetComponent<HandTarget>(out HandTarget target))
            return;


        // clicking our own hand
        if (target.owner == chopsticksPawn)
        {
            // can't select the selected hand
            if (target.side == chopsticksPawn.currentHandSelected.handSide)
            {
                Debug.Log("can't select the selected hand");
                return;
            }
                
            // split
            bool success = chopsticksPawn.SplitHand(target.GetHand(), chopsticksPawn.currentHandSelected);

            if(!success)
            {
                Debug.Log("can't split");
            }
            else
            {
                Debug.Log("split");
            }
        }
        else // clicking the opponent's hand
        {
            // check dead hand
            if (target.GetHand().fingers <= 0)
                return;

            chopsticksPawn.AttackHand(target.GetHand(), chopsticksPawn.currentHandSelected);
            Debug.Log("attack");
        }
    }

    private void HandleMouseOver()
    {
        hoveredHand = null;

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            hit.collider.TryGetComponent<HandTarget>(out hoveredHand);
        }
    }

    private void UpdateHighlights()
    {
        foreach (HandTarget target in handTargets)
        {
            target.Highlight.SetHighlight(GetHighlightState(target));
        }
    }

    private HighlightState GetHighlightState(HandTarget target)
    {
        if (!chopsticksPawn.IsMyTurn)
            return HighlightState.None;

        HandSide selectedSide = chopsticksPawn.currentHandSelected.handSide;

        if (selectedSide == HandSide.None)
            return target == hoveredHand ? HighlightState.Invalid : HighlightState.None;

        bool isOwnHand = target.owner == chopsticksPawn;

        bool isSelected = isOwnHand && target.side == selectedSide;

        bool isHovered = target == hoveredHand;

        // hover has more priority
        if (isHovered)
        {
            if (isSelected)
                return HighlightState.Invalid;

            if (isOwnHand)
                return HighlightState.Split;

            if (target.GetHand().fingers <= 0)
                return HighlightState.Invalid;

            return HighlightState.Attack;
        }

        // keep selection highligh when not hovering
        if (isSelected)
            return HighlightState.Selected;

        return HighlightState.None;
    }
}
