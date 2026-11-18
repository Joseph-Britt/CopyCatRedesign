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

    public SignSO[] GetPhrase() {
        return phrase;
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
    /// <param name="descriptorErrors">If the input phrase is incorrect, a Dictionary mapping descriptors (List<SignSO>) in the correct phrase to the descriptor (List<string>) that was incorrectly given instead</param>
    /// <returns>Whether the input phrase matches the correct phrase for this task</returns>
    public bool CheckPhrase(string[] inputPhrase, out Dictionary<SignSO, string> stringErrors, out Dictionary<Descriptor, List<string>> descriptorErrors) {
        stringErrors = new Dictionary<SignSO, string>();
        descriptorErrors = new Dictionary<Descriptor, List<string>>();
        if (inputPhrase.Length != phrase.Length) {
            return false;
        }

        bool phraseCorrect = true;
        int phraseIndex = 0;
        for (int d = 0; d < descriptors.Count; d++) {
            bool descriptorCorrect = true;
            List<string> inputDescriptor = new List<string>();
            // Loop through signs in dth descriptor
            for (int i = phraseIndex; i < phraseIndex + descriptors[d].GetDescription().Count; i++) {
                // Build input descriptor for output
                inputDescriptor.Add(inputPhrase[i]);
                // Check correctness string-by-string
                if (!inputPhrase[i].Equals(phrase[i].label.ToLower())) {
                    stringErrors.Add(phrase[i], inputPhrase[i]);
                    descriptorCorrect = false;
                }
            }
            if (!descriptorCorrect) {
                descriptorErrors.Add(descriptors[d], inputDescriptor);
                phraseCorrect = false;
            }
            phraseIndex += descriptors[d].GetDescription().Count;
        }
        return phraseCorrect;
    }

}
