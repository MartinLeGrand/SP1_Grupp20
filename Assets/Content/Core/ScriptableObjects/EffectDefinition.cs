using System;
using UnityEngine;

[CreateAssetMenu(fileName = "EffectDefinition", menuName = "Dice/EffectDefinition")]
public class EffectDefinition : ScriptableObject
{
    public enum EffectStage
    {
        OnRoll,
        OnSettle,
        OnEat,
        OnPullFromBag
    }
    
    public int ArcanaNumber;
    public string Name;
    public string Description;
    public Sprite CardSprite;
    public EffectStage Stage;
}
