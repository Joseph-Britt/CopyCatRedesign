using System.Collections.Generic;
using UnityEngine;

public class SignObject : MonoBehaviour {


    // TODO: upgrade this to handle abstract signs (e.g., colors, prepositions, etc.)
    [SerializeField] private SignSO signSO;


    private void Start() {
        GameManager.Instance.RegisterSignObject(this);
        GameManager.Instance.OnPhraseStarted += GameManager_OnPhraseStarted;
        GameManager.Instance.OnPhraseFailed += GameManager_OnPhraseFailed;
    }

    private void GameManager_OnPhraseStarted(object sender, System.EventArgs _) {
        RemoveHighlight();
    }

    private void GameManager_OnPhraseFailed(object sender, Dictionary<SignSO, string> errors) {
        if (errors.TryGetValue(signSO, out string inputSign)) {
            HighlightIncorrect(inputSign);
        } else {
            HighlightCorrect();
        }
    }

    public SignSO GetSignSO() {
        return signSO;
    }

    public void HighlightCorrect() {
        // TODO: may or may not need to implement => do we want to highlight correct or just incorrect?
    }

    public void HighlightIncorrect(string inputSign) {
        // TODO: highlight object to mark it incorrect (for now, we can just highlight objects and not worry about abstract signs like colors, on/below, etc.)
        // signSO.label is the correct sign they should've signed, inputSign is the incorrect one they actually signed instead (if you wanna do anything with those)
        Debug.Log(this + " was incorrect");
    }

    public void RemoveHighlight() {
        // TODO: remove the highlight from the object (this will be used to clear the feedback when we try again)
    }

}
