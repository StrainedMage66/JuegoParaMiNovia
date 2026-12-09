using UnityEngine;

[CreateAssetMenu(fileName = "NewDiceFace", menuName = "PicnicGame/Dice Face Data")]
public class DiceFaceData : ScriptableObject
{
    [Header("Identificación y Localización")]
    [Range(1, 6)] public int faceNumber = 1;
    public string eventTitleKey;
    public string eventHintKey;
    public Sprite faceIcon;

    [Header("Configuración del Evento")]
    public GameObject spawnPrefab;
    public int baseTargetCount = 3;
    public int pointsPerTarget = 150;
    [Tooltip("True para nubes/ardillas que atacan la manta; False para ítems o notas.")]
    public bool isThreat = false;
    public float moveSpeed = 2.5f;

    [Header("Rotación Visual del Dado 3D")]
    public Vector3 targetEulerAngles;
}