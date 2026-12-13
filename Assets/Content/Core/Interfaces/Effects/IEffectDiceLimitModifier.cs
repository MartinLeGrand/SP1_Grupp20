using System.Collections.Generic;
using UnityEngine;

public interface IEffectDiceLimitModifier
{
    int GetLimitBonus(EffectInstance effect, ScoringContext context);
}
