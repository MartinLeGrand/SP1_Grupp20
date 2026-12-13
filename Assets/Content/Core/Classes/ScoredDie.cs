using UnityEngine;

//This is the working record for dice while they are being scored, applying
//effects and weights without touching the real die.
public class ScoredDie
{
  public DiceBehaviour die;
  public DieDefinition Definition;

  // Raw value of the die pulled from its face by DiceBehaviour. Never changed, but copied to Value.
  public int RawValue;
  
  // Working value of the die. This is where we apply effects and calculations.
  public int Value;
  
  // How heavily the value is scored, usually 1, but can be 0 or 3 with The Tower, or 2 with Strength.
  public int Weight = 1;

  // For convenience
  public int Contribution => Value * Weight;
}
