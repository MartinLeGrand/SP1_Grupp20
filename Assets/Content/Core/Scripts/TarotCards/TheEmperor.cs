using System;
using System.Collections.Generic;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "4_TheEmperor", menuName = "Dice/Effects/4 The Emperor")]
public class TheEmperorEffect : EffectDefinition, IEffectFlatBonus
{
    public int PointBonus;
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        List<int> values = new List<int>();
        // sets all the values of the dice in a list to use
        foreach (ScoredDie die in dice)
        {
            values.Add(die.Value);
        }
        // sorts it from lowest to highest value
        values.Sort();
        int previousValue = values[0];
        int currentChain = 1;
        int maxChain = 0;
        for (int i = 0; i < values.Count; i++)
        {
            
            if (values[i] == previousValue+1) // if the next value is one more than the previous
            {
                currentChain++;
                previousValue = values[i];
            }
            else if (values[i] == previousValue)
            {
               // just here to do nothing if the next value is the same as the previous one
            }
            else
            {
                // checks if the current chain is longer than max chain
                // if yes adds current chain to max chain
                // then sets current chain to 0
                // and the previous value to the current item on the list
                if (currentChain > maxChain)
                {
                    maxChain = currentChain; 
                }
                currentChain = 1;
                previousValue = values[i];
            }
        }
        // makes one last check to make sure it has the correct version of the max chain
        if (currentChain > maxChain)
        {
            maxChain = currentChain; 
        }
        // if the chan was 1 it gives out a 0, in another case it gives the maxchain * 2
        return maxChain == 1 ? 0 : maxChain * PointBonus;
    }
}