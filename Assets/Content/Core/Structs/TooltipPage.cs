using System.Collections.Generic;
using UnityEngine;
 
// One page in the magnifying glass: what the icon looks like and what the text says.
public readonly struct TooltipPage
{
    public readonly Sprite Icon;
    public readonly string Text;
    public readonly bool IsCard;
 
    public TooltipPage(Sprite icon, string text, bool isCard = false)
    {
        Icon = icon;
        Text = text;
        IsCard = isCard;
    }
}