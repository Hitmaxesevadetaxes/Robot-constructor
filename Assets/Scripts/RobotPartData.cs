using UnityEngine;

public enum RobotPartType { Head, Torso, Legs }

[CreateAssetMenu(fileName = "NewRobotPart", menuName = "Robot Builder/Robot Part")]
public class RobotPartData : ScriptableObject
{
    public string partName;
    public RobotPartType partType;
    public GameObject prefab;

    [Space]
    public float weight;
    public float power;
}