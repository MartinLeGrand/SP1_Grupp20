using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "3_TheEmpress", menuName = "Dice/Effects/3 The Empress")]
public class TheEmpress : EffectDefinition, IEffectFlatBonus
{
    [SerializeField] private DieDefinition StandardDie;
    [SerializeField] private DieDefinition HighLowDie;
    [SerializeField] private DieDefinition LowDie;
    [SerializeField] private DieDefinition HighDie;
    
    public int PointBonus;
    
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        int normalDiceCount = 0;
        int highLowCount = 0;
        int lowCount = 0;
        int highCount = 0;

        int result = 0;
        
        foreach (ScoredDie die in dice)
        {
            if (die.Definition == StandardDie)
                normalDiceCount++;

            if (die.Definition == HighLowDie)
                highLowCount++;

            if (die.Definition == LowDie)
                lowCount++;

            if (die.Definition == HighDie)
                highCount++;
            
        }

        if (normalDiceCount == 1)
            result += 1;
        if (highLowCount == 1)
            result += 1;
        if (lowCount == 1)
            result += 1;
        if (highCount == 1)
            result += 1;

        return result * PointBonus;
    }
}