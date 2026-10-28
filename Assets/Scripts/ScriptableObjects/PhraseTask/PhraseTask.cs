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


    public string[] ToStringArray(SignSO[] signArray) {
        string[] stringArray = new string[signArray.Length];
        for (int i = 0; i < signArray.Length; i++) {
            stringArray[i] = signArray[i].label.ToLower();
        }
        return stringArray;
    }

    public SignSO[] GetSignVocab() => signVocab.AsReadOnlyList().ToArray();

    public SignSO[] GetSignPhrase() => signVocab.AsReadOnlyList().ToArray();

    public string[] GetVocab() {
        return ToStringArray(signVocab).AsReadOnlyList().ToArray();
    }

    public string[] GetPhrase() {
        return ToStringArray(signPhrase).AsReadOnlyList().ToArray();
    }

    /// <summary>
    /// Check if the input phrase matches the correct phrase for this task.
    /// </summary>
    /// <param name="inputPhrase">The input phrase to check</param>
    /// <param name="errors">If the input phrase is incorrect, a Dictionary mapping SignSOs in the correct phrase to the string that was incorrectly given instead</param>
    /// <returns>Whether the input phrase matches the correct phrase for this task</returns>
    public bool CheckPhrase(string[] inputPhrase, out Dictionary<SignSO, string> errors) {
        errors = new Dictionary<SignSO, string>();
        if (inputPhrase.Length != signPhrase.Length) {
            return false;
        }

        bool phraseCorrect = true;
        string[] correctPhrase = GetPhrase();
        for (int i = 0; i < inputPhrase.Length; i++) {
            if (inputPhrase[i] != correctPhrase[i]) {
                errors.Add(signPhrase[i], inputPhrase[i]);
                phraseCorrect = false;
            }
        }
        return phraseCorrect;
    }

}
