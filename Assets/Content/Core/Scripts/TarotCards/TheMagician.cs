using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "1_TheMagician", menuName = "Dice/Effects/1 The Magician")]
public class TheMagicianEffect : EffectDefinition, IEffectFlatBonus
{
    [SerializeField] private DieDefinition StandardDie;
    
    public int PointBonus;
    
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        int normalDiceCounted = 0;
        foreach (ScoredDie die in dice)
        {
            if (die.Definition == StandardDie)
                normalDiceCounted++;
        }
        return normalDiceCounted * PointBonus;
    }
}