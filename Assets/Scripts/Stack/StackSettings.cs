using UnityEngine;

[CreateAssetMenu(fileName = "StackSettings", menuName = "Stack/Stack Settings", order = 0)]
public class StackSettings : ScriptableObject
{

    [Header("General")]
    public int maxStackSize = 10;
    public float interactionInterval = 0.1f;
    public float itemHeight = 0.3f;
    
    [Header("Physics - Limits")]
    public float maxTilt = 15f;
    public float maxOffset = 0.05f;

    [Header("Physics - Smoothing")]
    public float tiltSmoothness = 8f;
    public float offsetSmoothness = 10f;
    
    [Header("Physics - Multipliers")]
    public float tiltMultiplier = 2f;
    public float offsetMultiplier = 0.01f;
    public float tiltPerLevelMultiplier = 0.15f;
    public  float curveFactor = 0.1f;

    
    [Header("Optimization")]
    public float speedChangeThreshold = 0.1f;
}