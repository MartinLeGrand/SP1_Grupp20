using UnityEngine;

[CreateAssetMenu(fileName = "0_TheFool", menuName = "Dice/Effects/0 The Fool")]
public class TheFoolEffect : EffectDefinition, IEffectValueRemap
{
    public int PointBonus;
    // The Fool's logic goes here once IEffectValueRemap has methods.
    void IEffectValueRemap.RemapValue(ScoredDie target, ScoredDie carrier, EffectInstance effect, ScoringContext scoringContext)
    {
        if (target.RawValue == 6)
        {
            target.Value = PointBonus;
        }
    }
}