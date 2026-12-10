using UnityEngine;

public class HandHighlight : MonoBehaviour
{
    public enum HighlightState
    {
        None,
        Selected,
        Attack,
        Split,
        Invalid
    }

    [Header("Reference")]
    [SerializeField] private SkinnedMeshRenderer handRenderer;

    [Header("Settings")]
    [SerializeField] private Color selectedColor = Color.yellow;
    [SerializeField] private Color attackColor = Color.red;
    [SerializeField] private Color splitColor = Color.cyan;
    [SerializeField] private Color invalidColor = Color.gray;

    [SerializeField] private float outlineWidth = 0.015f;

    private MaterialPropertyBlock propertyBlock;

    private const int OutlineMaterialIndex = 1;

    private void Awake()
    {
        // individual
        propertyBlock = new MaterialPropertyBlock();

        SetHighlight(HighlightState.None);
    }

    public void SetHighlight(HighlightState state)
    {
        Color color = state switch
        {
            HighlightState.Selected => selectedColor,
            HighlightState.Attack => attackColor,
            HighlightState.Split => splitColor,
            HighlightState.Invalid => invalidColor,
            _ => Color.clear
        };

        handRenderer.GetPropertyBlock(propertyBlock, OutlineMaterialIndex);

        propertyBlock.SetFloat("_OutlineEnabled", state == HighlightState.None ? 0f : 1f);

        propertyBlock.SetColor("_OutlineColor", color);
        propertyBlock.SetFloat("_OutlineWidth", outlineWidth);

        handRenderer.SetPropertyBlock(propertyBlock, OutlineMaterialIndex);
    }
}