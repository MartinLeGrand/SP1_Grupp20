using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public interface IEffectValueRemap
{
    void RemapValue(ScoredDie target, ScoredDie carrier, EffectInstance effect, ScoringContext context);
}
