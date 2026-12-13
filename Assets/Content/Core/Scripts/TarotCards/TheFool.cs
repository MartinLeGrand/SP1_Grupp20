using UnityEngine;

[CreateAssetMenu(fileName = "0_TheFool", menuName = "Dice/Effects/0 The Fool")]
public class TheFoolEffect : EffectDefinition, IEffectValueRemap
{
    // The Fool's logic goes here once IEffectValueRemap has methods.
    void IEffectValueRemap.RemapValue(ScoredDie target, ScoredDie carrier, EffectInstance effect, ScoringContext scoringContext)
    {
        if (carrier.RawValue == 6)
        {
            carrier.Value = 7;
        }
    }
}