using System.Collections.Generic;
using UnityEngine;

public interface IEffectWholeRollEffect
{
    void ModifyRoll(List<ScoredDie> dice, ScoredDie carrier, EffectInstance effect, ScoringContext context);
}
