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
    public event EventHandler<Dictionary<Descriptor, List<string>>> OnPhraseFailed;


    [SerializeField] private SLRInputManager slrInputManager;
    [SerializeField] private PhraseTaskSO phraseTaskSO;
    [Tooltip("Whether to focus the recognizer on the vocabulary provided in the PhraseTaskSO or allow all signs in the set.")]
    [SerializeField] private bool focus = true;


    private Dictionary<SignSO, List<SignObject>> signObjects;
    private PhraseParser parser;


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
        if (focus) {
            slrInputManager.Focus(phraseTaskSO.GetStringVocab());
        }
        parser = new PhraseParser(phraseTaskSO.GetPhrase());
    }

    private void SLRInputManager_OnPhraseCompleted(object sender, string[] inputPhrase) {
        if (parser.CheckPhrase(inputPhrase, out Dictionary<Descriptor, List<string>> errors)) {
            Debug.Log("Passed!");
            OnPhrasePassed?.Invoke(this, EventArgs.Empty);
        } else {
            Debug.Log("Failed :(");
            foreach((Descriptor d, List<string> s) in errors) {
                Debug.Log(d.ToString() + " signed as:");
                foreach (string error in s) {
                    Debug.Log("\t" + error);
                }
            }
            OnPhraseFailed?.Invoke(this, errors);
        }
    }

    //public void RegisterSignObject(SignObject signObject) {
    //    if (signObjects.TryGetValue(signObject.GetSignSO(), out List<SignObject> objectList)) {
    //        objectList.Add(signObject);
    //    } else {
    //        signObjects.Add(signObject.GetSignSO(), new List<SignObject> { signObject });
    //    }
    //}

    /// <summary>
    /// Unregister the given SignObject from the GameManager.
    /// </summary>
    /// <param name="signObject">The SignObject to unregister</param>
    /// <returns>Whether the given SignObject was in the Dictionary of registered SignObjects</returns>
    //public bool UnregisterSignObject(SignObject signObject) {
    //    if (signObjects.TryGetValue(signObject.GetSignSO(), out List<SignObject> objectList)) {
    //        objectList.Remove(signObject);
    //        if (objectList.Count <= 0) {
    //            signObjects.Remove(signObject.GetSignSO());
    //        }
    //        return true;
    //    }
    //    return false;
    //}

    public bool TryGetSignObjects(SignSO signSO, out List<SignObject> objectList) {
        if (signObjects.TryGetValue(signSO, out objectList)) {
            return true;
        }
        return false;
    }

    public void OnTriggerRecognizer(InputAction.CallbackContext context) {
        if (context.phase == InputActionPhase.Started) {
            _ = slrInputManager.TriggerRecognizerPhrase(phraseTaskSO.GetPhrase().Length, 3f);
            OnPhraseStarted?.Invoke(this, EventArgs.Empty);
        }
    }

    public SignSO[] GetPhrase() {
        return phraseTaskSO.GetPhrase();
    }

    public List<Descriptor> GetDescriptors() {
        return parser.GetDescriptors();
    }

    private void OnDestroy() {
        slrInputManager.OnPhraseCompleted -= SLRInputManager_OnPhraseCompleted;
    }

}
