using UnityEngine;

[CreateAssetMenu(fileName = "CopyCatSceneDataSO", menuName = "Scriptable Objects/CopyCatSceneDataSO")]
public class CopyCatSceneSO : ScriptableObject {


    [Tooltip("The list of available signs in this scene for the recognizer.")]
    public SignSO[] signs;
    [Tooltip("The list of signs in the correct phrase for this scene.")]
    public SignSO[] phrase;

}
