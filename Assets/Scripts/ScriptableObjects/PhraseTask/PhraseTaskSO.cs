using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "PhraseTaskSO", menuName = "Scriptable Objects/PhraseTaskSO")]
public class PhraseTaskSO : ScriptableObject {


    [Tooltip("The list of available signs in the vocabulary for the recognizer in this task.")]
    [SerializeField] private SignSO[] signVocab;
    [Tooltip("The list of signs in the correct phrase for this task.")]
    [SerializeField] private SignSO[] signPhrase;


    public SignSO[] GetVocab() => signVocab.AsReadOnlyList().ToArray();

    public SignSO[] GetPhrase() => signPhrase.AsReadOnlyList().ToArray();

    public string[] GetStringVocab() {
        return ToStringArray(signVocab).AsReadOnlyList().ToArray();
    }

    public string[] GetStringPhrase() {
        return ToStringArray(signPhrase).AsReadOnlyList().ToArray();
    }

    public static string[] ToStringArray(SignSO[] signArray) {
        string[] stringArray = new string[signArray.Length];
        for (int i = 0; i < signArray.Length; i++) {
            stringArray[i] = signArray[i].label.ToLower();
        }
        return stringArray;
    }

}
