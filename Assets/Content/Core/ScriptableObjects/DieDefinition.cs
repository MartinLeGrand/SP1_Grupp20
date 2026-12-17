using UnityEngine;

[CreateAssetMenu(fileName = "DieDefinition", menuName = "Dice/DieDefinition")]
public class DieDefinition : ScriptableObject
{
    public string displayName;
    public GameObject prefab;
    public int price;
    public Material affectedMaterial;
}
