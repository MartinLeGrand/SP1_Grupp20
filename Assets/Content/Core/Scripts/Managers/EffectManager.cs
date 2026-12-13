using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EffectManager : MonoBehaviour
{
    public void ApplyEffect(EffectInstance effect, List<ScoredDie> dice, List<BreakdownLine> lines, Action run)
    {
        int before = Sum(dice);
        
        run();
        
        int delta = Sum(dice) - before;
        
        Debug.Log(delta);
        
        if (delta != 0)
        {
            lines.Add(new BreakdownLine(effect.Definition.Name, delta, string.Empty));
        }
    }

    static int Sum(List<ScoredDie> dice)
    {
        int sum = 0;
        
        foreach (var die in dice)
        {
            sum += die.Contribution;
        }
        
        return sum;
    }
}
