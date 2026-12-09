using UnityEngine;

public class TooltipMagnifyingGlass : MonoBehaviour
{
    [SerializeField, TextArea(5, 8)]
    private string tooltipText;
    
    public string GetHoverText()
    {
        return tooltipText;
    }
}
