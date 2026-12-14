using System;
using UnityEngine;

[Serializable]
public class EffectInstance
{
    public EffectDefinition Definition;
    
    public EffectInstance(EffectDefinition definition)
    {
        Definition = definition;
    }
}
