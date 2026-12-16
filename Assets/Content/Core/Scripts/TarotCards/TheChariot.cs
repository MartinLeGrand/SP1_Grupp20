using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "7_TheChariot", menuName = "Dice/Effects/7 The Chariot")]
public class TheChariotEffect : EffectDefinition, IEffectFlatBonus
{
    public int PointBonus;
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        if (GameStateManager.Instance.Phase == GameStateManager.GamePhase.Shop)
        {
            return PointBonus;
        }
        
        return 0;
    }
}