using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour {


    public static GameManager Instance;


    public event EventHandler OnPhraseStarted;
    public event EventHandler OnPhrasePassed;
    public event EventHandler<Dictionary<SignSO, string>> OnPhraseFailed;


    [SerializeField] private SLRInputManager slrInputManager;
    [SerializeField] private PhraseTaskSO phraseTaskSO;


    private Dictionary<SignSO, List<SignObject>> signObjects;


    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Debug.LogError("There is more than one GameManager in the scene: " + this);
            Destroy(this);
        }

        signObjects = new Dictionary<SignSO, List<SignObject>>();
    }


    private void Start() {
        slrInputManager.OnPhraseCompleted += SLRInputManager_OnPhraseCompleted;
        slrInputManager.UpdateVocab(phraseTaskSO.GetVocab());
    }

    private void SLRInputManager_OnPhraseCompleted(object sender, string[] inputPhrase) {
        // TODO: remove eventually
        // Debug to check input
        if (phraseTaskSO.CheckPhrase(inputPhrase, out Dictionary<SignSO, string> errors)) {
            Debug.Log("Passed!");
            OnPhrasePassed?.Invoke(this, EventArgs.Empty);
        } else {
            Debug.Log("Failed :(");
            OnPhraseFailed?.Invoke(this, errors);
            //foreach (KeyValuePair<SignSO, string> error in errors) {
            //    Debug.Log(error.Key.label + " was incorrectly signed as " + error.Value);
            //}
            // Explicitly tell each registered SignObject that failed to highlight
            foreach (KeyValuePair<SignSO, string> error in errors) {
                if (TryGetSignObjects(error.Key, out List<SignObject> objectList)) {
                    foreach (SignObject obj in objectList) {
                        obj.HighlightIncorrect(error.Value);
                    }
                }
            }
        }
    }


    public void RegisterSignObject(SignObject signObject) {
        if (signObjects.TryGetValue(signObject.GetSignSO(), out List<SignObject> objectList)) {
            objectList.Add(signObject);
        } else {
            signObjects.Add(signObject.GetSignSO(), new List<SignObject> { signObject });
        }
    }

    /// <summary>
    /// Unregister the given SignObject from the GameManager.
    /// </summary>
    /// <param name="signObject">The SignObject to unregister</param>
    /// <returns>Whether the given SignObject was in the Dictionary of registered SignObjects</returns>
    public bool UnregisterSignObject(SignObject signObject) {
        if (signObjects.TryGetValue(signObject.GetSignSO(), out List<SignObject> objectList)) {
            objectList.Remove(signObject);
            if (objectList.Count <= 0) {
                signObjects.Remove(signObject.GetSignSO());
            }
            return true;
        }
        return false;
    }

    public bool TryGetSignObjects(SignSO signSO, out List<SignObject> objectList) {
        if (signObjects.TryGetValue(signSO, out objectList)) {
            return true;
        }
        return false;
    }

    public void OnTriggerRecognizer(InputAction.CallbackContext context) {
        if (context.phase == InputActionPhase.Started) {
            _ = slrInputManager.TriggerRecognizerPhrase(3, 3f);
            OnPhraseStarted?.Invoke(this, EventArgs.Empty);
        }
    }

    private void OnDestroy() {
        slrInputManager.OnPhraseCompleted -= SLRInputManager_OnPhraseCompleted;
    }

}
