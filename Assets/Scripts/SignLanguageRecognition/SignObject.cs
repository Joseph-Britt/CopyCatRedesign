using System.Collections.Generic;
using UnityEngine;

public class SignObject : MonoBehaviour {


    [SerializeField] private List<SignSO> description;

    [Header("Highlighting")]
    [SerializeField] private Color incorrectColor = Color.red;
    [SerializeField] private GameObject correctSpriteObject;
    
    
    private Renderer objectRenderer;
    private Color originalColor = Color.white;
    private Descriptor descriptor;


    private void Awake() {
        objectRenderer = GetComponentInChildren<Renderer>();
        if (objectRenderer is SpriteRenderer spriteRenderer) {
            originalColor = spriteRenderer.color;
        }
        descriptor = new Descriptor(description);
    }

    private void Start() {
        if (GameManager.Instance != null) {
            //GameManager.Instance.RegisterSignObject(this);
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

    private void GameManager_OnPhraseFailed(object sender, Dictionary<Descriptor, List<string>> errors) {
        if (description != null && errors.TryGetValue(descriptor, out List<string> inputDescription)) {
            HighlightIncorrect(inputDescription);
        }
    }

    public Descriptor GetDescriptor() {
        return descriptor;
    }

    private void HighlightCorrect() {
        Debug.Log(gameObject.name + " HighlightCorrect WAS CALLED!");
        if (correctSpriteObject != null) {
            correctSpriteObject.SetActive(true);
        }
    }

    private void HighlightIncorrect(List<string> inputDescription) {
        Debug.Log(gameObject.name + " (" + descriptor.ToString() + ") was incorrect! Received: " + inputDescription);
        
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
