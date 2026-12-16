using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "21_TheWorld", menuName = "Dice/Effects/21 The World")]
public class TheWorldEffect : EffectDefinition, IEffectFlatBonus
{
    public int PointBonus;
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        return PointBonus;
    }
}