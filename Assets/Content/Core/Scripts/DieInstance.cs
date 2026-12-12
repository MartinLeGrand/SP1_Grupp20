using System.Collections.Generic;
using UnityEngine;

// This script is used to save dice and their effects as a single reference for the bag to use.
public class DieInstance
{
    public DieDefinition DieDefinition;
    public List<EffectInstance> Effects;
}
