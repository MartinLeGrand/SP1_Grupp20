using System;
using System.Collections.Generic;
using UnityEngine;

// This script is used to save dice and their effects as a single reference for the bag to use.
[Serializable]
public class DieInstance
{
    public DieDefinition DieDefinition;
    public List<EffectInstance> Effects = new List<EffectInstance>();

    public DieInstance(DieDefinition definition, List<EffectInstance> effects)
    {
        this.DieDefinition =  definition;
        this.Effects = effects;
    }

    public DieInstance()
    {
        
    }
}
