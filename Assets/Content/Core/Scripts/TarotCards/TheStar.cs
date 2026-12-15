using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "17_TheStar", menuName = "Dice/Effects/17 The Star")]
public class TheStarEffect : EffectDefinition, IEffectFlatBonus
{
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        return context.DiceInBag == 0 ? 5 : 0;
    }
}