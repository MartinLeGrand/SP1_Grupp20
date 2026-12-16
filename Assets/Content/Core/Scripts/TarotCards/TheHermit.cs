using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "9_TheHermit", menuName = "Dice/Effects/9 The Hermit")]
public class TheHermitEffect : EffectDefinition, IEffectFlatBonus
{
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        return EatDiceZone.NomNomCount;
    }
}