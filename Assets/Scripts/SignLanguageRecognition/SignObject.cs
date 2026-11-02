using System.Collections.Generic;
using UnityEngine;

public class SignObject : MonoBehaviour {

    [SerializeField] private SignSO signSO;

    [Header("Highlighting")]
    [SerializeField] private Color incorrectColor = Color.red;
    private Renderer objectRenderer;
    private Color originalColor = Color.white;
    [SerializeField] private GameObject correctSpriteObject;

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
            GameManager.Instance.OnPhrasePassed += Instance_OnPhrasePassed;
            GameManager.Instance.OnPhraseFailed += GameManager_OnPhraseFailed;
        }
    }

    private void Instance_OnPhrasePassed(object sender, System.EventArgs _) {
        HighlightCorrect();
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

    private void HighlightCorrect() {
        Debug.Log(gameObject.name + " HighlightCorrect WAS CALLED!");
        if (correctSpriteObject != null) {
            correctSpriteObject.SetActive(true);
        }
    }

    private void HighlightIncorrect(string inputSign) {
        Debug.Log(gameObject.name + " (" + signSO?.label + ") was incorrect! Received: " + inputSign);
        
        if (objectRenderer is SpriteRenderer spriteRenderer) {
            spriteRenderer.color = incorrectColor; // Turns sprite red
        }
    }

    private void RemoveHighlight() {
        if (objectRenderer is SpriteRenderer spriteRenderer) {
            spriteRenderer.color = originalColor; // Restores original color
        }
        if (correctSpriteObject != null) {
            correctSpriteObject.SetActive(false); // <-- Add this line
        }
    }
}
