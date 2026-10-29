using System.Collections.Generic;
using UnityEngine;

public class SignObject : MonoBehaviour {

    [SerializeField] private SignSO signSO;

    [Header("Highlighting")]
    [SerializeField] private Color incorrectColor = Color.red;
    private Renderer objectRenderer;
    private Color originalColor = Color.white;

    private void Awake() {
        objectRenderer = GetComponentInChildren<Renderer>();
        if (objectRenderer is SpriteRenderer spriteRenderer) {
            originalColor = spriteRenderer.color;
        }
    }

    private void Start() {
        if (GameManager.Instance != null) {
            GameManager.Instance.RegisterSignObject(this);
            GameManager.Instance.OnPhraseStarted += GameManager_OnPhraseStarted;
            GameManager.Instance.OnPhraseFailed += GameManager_OnPhraseFailed;
        }
    }

    private void GameManager_OnPhraseStarted(object sender, System.EventArgs _) {
        RemoveHighlight();
    }

    private void GameManager_OnPhraseFailed(object sender, Dictionary<SignSO, string> errors) {
        if (signSO != null && errors.TryGetValue(signSO, out string inputSign)) {
            HighlightIncorrect(inputSign);
        }
    }

    public SignSO GetSignSO() {
        return signSO;
    }

    public void HighlightCorrect() {
        // Optional
    }

    public void HighlightIncorrect(string inputSign) {
        Debug.Log(gameObject.name + " (" + signSO?.label + ") was incorrect! Received: " + inputSign);
        
        if (objectRenderer is SpriteRenderer spriteRenderer) {
            spriteRenderer.color = incorrectColor; // Turns sprite red
        }
    }

    public void RemoveHighlight() {
        if (objectRenderer is SpriteRenderer spriteRenderer) {
            spriteRenderer.color = originalColor; // Restores original color
        }
    }
}
