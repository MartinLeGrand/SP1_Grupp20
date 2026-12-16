using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "20_Judgement", menuName = "Dice/Effects/20 Judgement")]
public class JudgementEffect : EffectDefinition, IEffectFlatBonus
{
    public int PointBonus;
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        int result = PointBonus - context.DeckSize;
        result = Math.Max(result, 0);
        return result;
    }
}