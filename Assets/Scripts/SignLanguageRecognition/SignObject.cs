using System.Collections.Generic;
using UnityEngine;

public class SignObject : MonoBehaviour {


    [SerializeField] private List<SignSO> description;
    [Tooltip("Whether this object is referenced by the correct phrase and should thus be highlighted for feedback.")]
    [SerializeField] private bool doHighlight = false;

    [Header("Highlighting")]
    [SerializeField] private Color incorrectColor = Color.red;
    [SerializeField] private GameObject correctSpriteObject;
    
    
    private SpriteRenderer spriteRenderer;
    private Color originalColor = Color.white;
    private Descriptor descriptor;
    private float highlightPulseTimer = 0f;
    private float highlightPulseDuration = 1f;
    private float highlightDelayBetweenPulses = 1f;
    private enum HighlightState {
        NoHighlight,
        DelayBetween,
        Increasing,
        Decreasing
    }
    private HighlightState highlightState = HighlightState.NoHighlight;


    private void Awake() {
        if ((spriteRenderer = GetComponentInChildren<SpriteRenderer>()) != null) {
            originalColor = spriteRenderer.color;
        }
        descriptor = new Descriptor(description);
    }

    private void Start() {
        //GameManager.Instance.RegisterSignObject(this);
        GameManager.Instance.OnPhraseStarted += GameManager_OnPhraseStarted;
        GameManager.Instance.OnPhrasePassed += GameManager_OnPhrasePassed;
        GameManager.Instance.OnPhraseFailed += GameManager_OnPhraseFailed;
    }

    private void Update() {
        switch (highlightState) {
            default:
            case HighlightState.NoHighlight:
                break;
            case HighlightState.DelayBetween:
                highlightPulseTimer += Time.deltaTime;
                if (highlightPulseTimer >= highlightDelayBetweenPulses) {
                    highlightState = HighlightState.Increasing;
                    highlightPulseTimer = 0f;
                }
                break;
            case HighlightState.Increasing:
                highlightPulseTimer += Time.deltaTime;
                if (highlightPulseTimer >= highlightPulseDuration) {
                    highlightState = HighlightState.Decreasing;
                    highlightPulseTimer = 1f;
                }
                if (spriteRenderer != null) {
                    spriteRenderer.color = Color.Lerp(originalColor, incorrectColor, highlightPulseTimer);
                }
                break;
            case HighlightState.Decreasing:
                highlightPulseTimer -= Time.deltaTime;
                if (highlightPulseTimer <= 0f) {
                    highlightState = HighlightState.DelayBetween;
                    highlightPulseTimer = 0f;
                }
                if (spriteRenderer != null) {
                    spriteRenderer.color = Color.Lerp(originalColor, incorrectColor, highlightPulseTimer);
                }
                break;
        }

        //highlightPulseTimer += highlightPulseDirection * Time.deltaTime;
        //if (highlightPulseDirection > 0 && highlightPulseTimer >= highlightPulseDuration) {
        //    highlightPulseDirection = -1;
        //    highlightPulseTimer = 1f;
        //} else if (highlightPulseDirection < 0 && highlightPulseTimer <= 0f) {
        //    highlightPulseDirection = 1;
        //    highlightPulseTimer = 0f;
        //}
    }


    private void GameManager_OnPhraseStarted(object sender, int phraseLength) {
        RemoveHighlight();
    }

    private void GameManager_OnPhrasePassed(object sender, System.EventArgs e) {
        if (doHighlight) {
            HighlightCorrect();
        }
    }

    private void GameManager_OnPhraseFailed(object sender, GameManager.PhraseFailedEventArgs e) {
        if (doHighlight && description != null && e.descriptorErrors.TryGetValue(descriptor, out List<string> inputDescription)) {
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
        highlightState = HighlightState.Increasing;
        highlightPulseTimer = 0f;
        //if (objectRenderer is SpriteRenderer spriteRenderer) {
        //    spriteRenderer.color = incorrectColor; // Turns sprite red
        //}
    }

    private void RemoveHighlight() {
        highlightState = HighlightState.NoHighlight;
        if (spriteRenderer != null) {
            spriteRenderer.color = originalColor; // Restores original color
        }
        if (correctSpriteObject != null) {
            correctSpriteObject.SetActive(false);
        }
    }

    private void OnDestroy() {
        GameManager.Instance.OnPhraseStarted += GameManager_OnPhraseStarted;
        GameManager.Instance.OnPhrasePassed += GameManager_OnPhrasePassed;
        GameManager.Instance.OnPhraseFailed += GameManager_OnPhraseFailed;
    }

}
