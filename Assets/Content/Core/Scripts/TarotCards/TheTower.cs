using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "16_TheTower", menuName = "Dice/Effects/16 The Tower")]
public class TheTowerEffect : EffectDefinition, IEffectWholeRollEffect
{
    void IEffectWholeRollEffect.ModifyRoll(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {   
        /*
        int highestValue = 0;
        ScoredDie previousHighestDie = null;
        
        foreach (ScoredDie die in dice)
        {
            if (die.RawValue > highestValue)
            {
                highestValue = die.RawValue;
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

        carrier.Value = previousHighestDie.RawValue;
        carrier.Weight = 3;
        */
    }
}