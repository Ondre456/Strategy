using UnityEngine;

[CreateAssetMenu(fileName = "WorkerBotConfig", menuName = "Configs/WorkerBotConfig")]
public class WorkerBotConfig : ScriptableObject
{
    [Header("Movement")]
    public float MoveSpeed = 3f;
    public float StopDistance = 0.8f;
    public float RotationSpeed = 120f;

    [Header("Carry")]
    public Vector3 CarryOffset = new Vector3(0f, 0.5f, 0.8f);
    public float CarryScaleMultiplier = 0.4f;
}
