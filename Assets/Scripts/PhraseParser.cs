using Gtk.Sign;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class PhraseParser {


    private SignSO[] phrase;
    private List<Descriptor> descriptors;


    public PhraseParser(SignSO[] phrase) {
        this.phrase = phrase;
        descriptors = new List<Descriptor>();

        List<SignSO> description = new List<SignSO>();
        foreach (SignSO signSO in phrase) {
            description.Add(signSO);
            if (!signSO.isDescriptor) {
                descriptors.Add(new Descriptor(description));
                description = new List<SignSO>();
            }
        }
    }

    public List<Descriptor> GetDescriptors() {
        return descriptors;
    }

    public override string ToString() {
        StringBuilder sb = new StringBuilder();
        for (int d = 0; d < descriptors.Count; d++) {
            if (d > 0) {
                sb.Append("\n");
            }
            sb.Append(descriptors[d].ToString());
        }
        return sb.ToString();
    }

    /// <summary>
    /// Check if the input phrase matches the correct phrase for this task.
    /// </summary>
    /// <param name="inputPhrase">The input phrase to check</param>
    /// <param name="errors">If the input phrase is incorrect, a Dictionary mapping descriptors (List<SignSO>) in the correct phrase to the descriptor (List<string>) that was incorrectly given instead</param>
    /// <returns>Whether the input phrase matches the correct phrase for this task</returns>
    public bool CheckPhrase(string[] inputPhrase, out Dictionary<Descriptor, List<string>> errors) {
        errors = new Dictionary<Descriptor, List<string>>();
        if (inputPhrase.Length != phrase.Length) {
            return false;
        }

        bool phraseCorrect = true;
        int inputPhraseIndex = 0;
        for (int d = 0; d < descriptors.Count; d++) {
            // Build descriptor from input to check
            List<string> inputDescriptor = new List<string>();
            for (int i = 0; i < descriptors[d].GetDescription().Count; i++) {
                inputDescriptor.Add(inputPhrase[inputPhraseIndex + i]);
            }
            inputPhraseIndex += descriptors[d].GetDescription().Count;

            // Check input against correct phrase
            string[] inputStrings = inputDescriptor.ToArray();
            string[] correctStrings = descriptors[d].GetStringArray();
            for (int j = 0; j < correctStrings.Length; j++) {
                if (!inputStrings[j].Equals(correctStrings[j])) {
                    errors.Add(descriptors[d], inputDescriptor);
                    phraseCorrect = false;
                    break;
                }
            }
        }
        return phraseCorrect;
    }

}
