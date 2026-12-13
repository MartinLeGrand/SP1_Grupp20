using System.Collections.Generic;
using UnityEngine;

public interface IEffectFlatBonus
{
    int GetBonus(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context);
}
