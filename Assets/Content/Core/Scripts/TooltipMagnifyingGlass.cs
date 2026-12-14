using UnityEngine;

public class TooltipMagnifyingGlass : MonoBehaviour
{
    [SerializeField, TextArea(5, 8)]
    private string tooltipText;

    public bool ShowHover()
    {
        if (gameObject.TryGetComponent(out ToggleVisibility toggleVisibility))
        {
            return toggleVisibility.isVisible;
        }
        return true;
    }
    
    public string GetHoverText()
    {
        return tooltipText;
    }
}
