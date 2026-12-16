using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "17_TheStar", menuName = "Dice/Effects/17 The Star")]
public class TheStarEffect : EffectDefinition, IEffectFlatBonus
{
    public int PointBonus;
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {   
        // if dice in bag is equal to 0 it gives +5 points
        return context.DiceInBag == 0 ? PointBonus : 0;
    }
}