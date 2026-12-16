using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "16_TheTower", menuName = "Dice/Effects/16 The Tower")]
public class TheTowerEffect : EffectDefinition, IEffectWholeRollEffect
{
    public int WeightBonus;
    void IEffectWholeRollEffect.ModifyRoll(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {   
        int highestValue = 0;
        ScoredDie previousHighestDie = null;
        
        foreach (ScoredDie die in dice)
        {
            if (die.Value > highestValue)
            {
                highestValue = die.Value;
                if (previousHighestDie != null)
                {
                    previousHighestDie.Weight = 0;
                }
                previousHighestDie = die;
            }
            else
            {
                die.Weight = 0;
            }
        }
        if (previousHighestDie != null) 
            previousHighestDie.Weight = WeightBonus;
    }
}