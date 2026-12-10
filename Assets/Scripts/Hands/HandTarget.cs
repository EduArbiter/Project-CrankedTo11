using UnityEngine;
using HandSide = ChopsticksPawn.HandSide;

public class HandTarget : MonoBehaviour
{
    [SerializeField] public ChopsticksPawn owner;
    [SerializeField] public HandSide side;
    
    public HandHighlight Highlight { get; private set; }

    private void Awake()
    {
        Highlight = GetComponent<HandHighlight>();
    }

    public ChopsticksPawn.Hand GetHand()
    {
        return side == HandSide.Left ? owner.LeftHand : owner.RightHand;
    }
}
