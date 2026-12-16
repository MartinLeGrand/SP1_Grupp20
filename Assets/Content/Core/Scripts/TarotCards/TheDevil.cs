using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "15_TheDevil", menuName = "Dice/Effects/15 The Devil")]
public class TheDevilEffect : EffectDefinition, IEffectFlatBonus
{
    public int PointBonus;
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        return context.RevolverBulletCount * PointBonus;
    }
}