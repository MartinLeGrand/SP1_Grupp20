using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
 
public class TooltipMagnifyingGlass : MonoBehaviour
{
    [FormerlySerializedAs("tooltipText")]
    [SerializeField, TextArea(5, 8)] private string infoText;
 
    [SerializeField, TextArea(5, 8)] private string loreText;
 
    // Used by the tarot cards, which change what they are every restock
    public void SetTexts(string info, string lore = "")
    {
        infoText = info;
        loreText = lore;
    }
 
    public bool ShowHover()
    {
        if (TryGetComponent(out ToggleVisibility toggleVisibility))
            return toggleVisibility.isVisible;
 
        return true;
    }
 
    // Fills the list in the order the pages will be shown
    public void BuildPages(List<TooltipPage> pages, Sprite infoIcon, Sprite loreIcon)
    {
        pages.Clear();
 
        if (!string.IsNullOrWhiteSpace(infoText))
            pages.Add(new TooltipPage(infoIcon, infoText));
 
        if (!string.IsNullOrWhiteSpace(loreText))
            pages.Add(new TooltipPage(loreIcon, loreText));
 
        // Dice (or anything else later on) can add their own pages after these
        if (TryGetComponent(out ITooltipPageProvider provider))
            provider.AddTooltipPages(pages);
    }
}