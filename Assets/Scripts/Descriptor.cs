using System.Collections.Generic;
using System.Text;

public class Descriptor {


    private List<SignSO> description;


    public Descriptor(List<SignSO> description) {
        this.description = description;
    }

    public List<SignSO> GetDescription() {
        return description;
    }

    public string[] GetStringArray() {
        return PhraseTaskSO.ToStringArray(description.ToArray());
    }

    public override string ToString() {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < description.Count; i++) {
            if (i > 0) {
                sb.Append(" ");
            }
            sb.Append(description[i].ToString());
        }
        return sb.ToString();
    }

    public override bool Equals(object other) {
        if (other == null) {
            return false;
        }
        if (other.GetType() != typeof(Descriptor)) {
            return false;
        }
        Descriptor d = (Descriptor)other;
        if (d.description == null) {
            return description == null;
        }
        if (d.description.Count != description.Count) {
            return false;
        }

        for (int i = 0; i < description.Count; i++) {
            if (!d.description[i].Equals(description[i])) {
                return false;
            }
        }
        return true;
    }

    public override int GetHashCode() {
        int hash = 0;
        int factor = 1;
        foreach (SignSO s in description) {
            hash += s.GetHashCode() * factor;
            factor *= 2;
        }
        return hash;
    }

}
