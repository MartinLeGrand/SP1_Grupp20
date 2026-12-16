using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "10_WheelOfFortune", menuName = "Dice/Effects/10 Wheel of Fortune")]
public class WheelOfFortuneEffect : EffectDefinition, IEffectFlatBonus
{
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        return RevolverSystem.Instance.SurvivedShots * 2;
    }
}