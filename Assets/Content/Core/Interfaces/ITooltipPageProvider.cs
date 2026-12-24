using System.Collections.Generic;
using UnityEngine;

// Implement this on anything that wants to add extra pages to its tooltip.
public interface ITooltipPageProvider
{
    void AddTooltipPages(List<TooltipPage> pages);
}