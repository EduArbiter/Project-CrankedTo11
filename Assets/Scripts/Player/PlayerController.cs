using UnityEngine;
using UnityEngine.InputSystem;
using HandSide = ChopsticksPawn.HandSide;


public class PlayerController : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private ChopsticksPawn chopsticksPawn;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!chopsticksPawn.IsMyTurn) 
            return;

        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            SelectHand(chopsticksPawn.LeftHand);
        }

        if(Keyboard.current.dKey.wasPressedThisFrame)
        {
            SelectHand(chopsticksPawn.RightHand);
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandleMouseClick();
        }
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
}
