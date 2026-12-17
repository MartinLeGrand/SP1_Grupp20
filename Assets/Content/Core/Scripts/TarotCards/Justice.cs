using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "11_Justice", menuName = "Dice/Effects/11 Justice")]
public class JusticeEffect : EffectDefinition, IEffectFlatBonus
{
    public int PointBonus;
    int IEffectFlatBonus.GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context)
    {
        return RevolverSystem.Instance.AllTimeSurvivedShots * PointBonus;
    }
}