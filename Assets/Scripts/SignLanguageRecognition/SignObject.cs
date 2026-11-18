using System.Collections.Generic;
using UnityEngine;

public class SignObject : MonoBehaviour {


    [SerializeField] private List<SignSO> description;
    [Tooltip("Whether this object is referenced by the correct phrase and should thus be highlighted for feedback.")]
    [SerializeField] private bool doHighlight = false;

    [Header("Highlighting")]
    [SerializeField] private Color incorrectColor = Color.red;
    [SerializeField] private GameObject correctSpriteObject;
    
    
    private Renderer objectRenderer;
    private Color originalColor = Color.white;
    private Descriptor descriptor;
    private bool highlightIncorrect = false;
    private float highlightPulseTimer = 0f;
    private float highlightPulseDuration = 1f;
    private int highlightPulseDirection = 1;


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

    private void Update() {
        if (!highlightIncorrect) {
            return;
        }

        highlightPulseTimer += highlightPulseDirection * Time.deltaTime;
        if (highlightPulseDirection > 0 && highlightPulseTimer >= highlightPulseDuration) {
            highlightPulseDirection = -1;
            highlightPulseTimer = 1f;
        } else if (highlightPulseDirection < 0 && highlightPulseTimer <= 0f) {
            highlightPulseDirection = 1;
            highlightPulseTimer = 0f;
        }
        if (objectRenderer is SpriteRenderer spriteRenderer) {
            spriteRenderer.color = Color.Lerp(originalColor, incorrectColor, highlightPulseTimer);
        }
    }

    private void Instance_OnPhrasePassed(object sender, System.EventArgs _) {
        if (doHighlight) {
            HighlightCorrect();
        }
    }

    private void GameManager_OnPhraseStarted(object sender, System.EventArgs _) {
        RemoveHighlight();
    }

    private void GameManager_OnPhraseFailed(object sender, Dictionary<Descriptor, List<string>> errors) {
        if (doHighlight && description != null && errors.TryGetValue(descriptor, out List<string> inputDescription)) {
            HighlightIncorrect(inputDescription);
        }
    }

    public Descriptor GetDescriptor() {
        return descriptor;
    }

    private void HighlightCorrect() {
        //Debug.Log(gameObject.name + " HighlightCorrect WAS CALLED!");
        if (correctSpriteObject != null) {
            correctSpriteObject.SetActive(true);
        }
    }

    private void HighlightIncorrect(List<string> inputDescription) {
        //Debug.Log(gameObject.name + " (" + descriptor.ToString() + ") was incorrect! Received: " + inputDescription);
        highlightIncorrect = true;
        highlightPulseDirection = 1;
        highlightPulseTimer = 0f;
        //if (objectRenderer is SpriteRenderer spriteRenderer) {
        //    spriteRenderer.color = incorrectColor; // Turns sprite red
        //}
    }

    private void RemoveHighlight() {
        highlightIncorrect = false;
        if (objectRenderer is SpriteRenderer spriteRenderer) {
            spriteRenderer.color = originalColor; // Restores original color
        }
        if (correctSpriteObject != null) {
            correctSpriteObject.SetActive(false);
        }
    }
}
