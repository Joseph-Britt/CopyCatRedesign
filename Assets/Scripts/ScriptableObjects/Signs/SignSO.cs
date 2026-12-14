using UnityEngine;

[CreateAssetMenu(fileName = "SignSO", menuName = "Scriptable Objects/SignSO")]
public class SignSO : ScriptableObject {


    public string label { get { return name; } private set { } }
    [Tooltip("Whether this sign modifies another sign (e.g., if it is an adjective, adverb, etc.)." + 
        " This will cause this sign to be attached to the descriptor for the object it describes (e.g., red monkey, light blue bed, tall giraffe).")]
    public bool isDescriptor = false;


    public override string ToString() {
        return label;
    }

    public override bool Equals(object other) {
        if (other == null || other.GetType() != typeof(SignSO)) {
            return false;
        }
        SignSO s = (SignSO)other;
        return s.isDescriptor == isDescriptor && s.label == label;
    }

    public override int GetHashCode() {
        return label.GetHashCode() + isDescriptor.GetHashCode();
    }

}
