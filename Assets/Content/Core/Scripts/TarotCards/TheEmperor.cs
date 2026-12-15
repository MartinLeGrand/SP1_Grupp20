using System;
using System.Collections.Generic;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "4_TheEmperor", menuName = "Dice/Effects/4 The Emperor")]
public class TheEmperorEffect : EffectDefinition, IEffectFlatBonus
{
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        List<int> values = new List<int>();
        foreach (ScoredDie die in dice)
        {
            values.Add(die.Value);
        }
        values.Sort();
        for (int i = 0; i < values.Count; i++)
        {
            Debug.Log($"Value {i}: {values[i]}");
        }
        
        int previousValue = values[0];
        int currentChain = 1;
        int maxChain = 0;
        for (int i = 0; i < values.Count; i++)
        {
            Debug.Log("previous value: " + previousValue);
            Debug.Log("current value: " + values[i]);
            Debug.Log("current chain: " + currentChain);
            if (values[i] == previousValue+1) // if the next value is one more than the previous
            {
                currentChain++;
                previousValue = values[i];
            }
            else if (values[i] == previousValue)
            {
               // just here to do nothing if the next value is the same as the previous one
               Debug.Log("skipped cuz equal");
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
        
        Debug.Log("max chain: " + maxChain);
        return maxChain == 1 ? 0 : maxChain * 2;
    }
}