using System;
using UnityEngine;

[CreateAssetMenu(fileName = "2_TheHighPriestess", menuName = "Dice/Effects/2 The High Priestess")]
public class TheHighPriestess : EffectDefinition, IEffectValueRemap
{
    public int PointBonus;
    void IEffectValueRemap.RemapValue(ScoredDie target, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        if (target.RawValue == 0)
        {
            target.Value = PointBonus;
        }
    }
}