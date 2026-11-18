using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {


    public static GameManager Instance;


    public class PhraseFailedEventArgs : EventArgs {
        public Dictionary<SignSO, string> stringErrors;
        public Dictionary<Descriptor, List<string>> descriptorErrors;
        public PhraseFailedEventArgs(Dictionary<SignSO, string> stringErrors, Dictionary<Descriptor, List<string>> descriptorErrors) {
            this.stringErrors = stringErrors;
            this.descriptorErrors = descriptorErrors;
        }
    }


    // Sign events
    public event EventHandler<float> OnSignStarted;
    public event EventHandler<string> OnSignRecognized;
    // Phrase events
    public event EventHandler<int> OnPhraseStarted;
    public event EventHandler OnPhrasePassed;
    public event EventHandler<PhraseFailedEventArgs> OnPhraseFailed;


    [SerializeField] private string nextSceneName;
    [SerializeField] private SLRInputManager slrInputManager;
    [SerializeField] private PhraseTaskSO phraseTaskSO;
    [Tooltip("Whether to focus the recognizer on the vocabulary provided in the PhraseTaskSO or allow all signs in the set.")]
    [SerializeField] private bool focus = true;
    [SerializeField] private float signingDuration = 3f;
    [SerializeField] private float delayBetweenSigns = 0f;


    private Dictionary<SignSO, List<SignObject>> signObjects;
    private PhraseParser parser;
    private enum SigningState {
        Idle,
        Signing,
        Passed,
    }
    private SigningState signingState;


    private void Awake() {
        if (Instance == null) {
            Instance = this;
        } else {
            Debug.LogError("There is more than one GameManager in the scene: " + this);
            Destroy(this);
        }

        signObjects = new Dictionary<SignSO, List<SignObject>>();
        signingState = SigningState.Idle;
    }

    private void Start() {
        slrInputManager.OnSignStarted += SLRInputManager_OnSignStarted;
        slrInputManager.OnSignRecognized += SLRInputManager_OnSignRecognized;
        slrInputManager.OnPhraseStarted += SLRInputManager_OnPhraseStarted;
        slrInputManager.OnPhraseCompleted += SLRInputManager_OnPhraseCompleted;
        if (focus) {
            slrInputManager.Focus(phraseTaskSO.GetStringVocab());
        }
        parser = new PhraseParser(phraseTaskSO.GetPhrase());
    }

    private void SLRInputManager_OnSignStarted(object sender, float delay) {
        OnSignStarted?.Invoke(this, delay);
    }

    private void SLRInputManager_OnSignRecognized(object sender, string label) {
        OnSignRecognized?.Invoke(this, label);
    }

    private void SLRInputManager_OnPhraseStarted(object sender, int phraseLength) {
        signingState = SigningState.Signing;
        OnPhraseStarted?.Invoke(this, phraseLength);
    }

    private void SLRInputManager_OnPhraseCompleted(object sender, string[] inputPhrase) {
        if (parser.CheckPhrase(inputPhrase, out Dictionary<SignSO, string> stringErrors, out Dictionary<Descriptor, List<string>> descriptorErrors)) {
            Debug.Log("Passed!");
            signingState = SigningState.Passed;
            OnPhrasePassed?.Invoke(this, EventArgs.Empty);
            StartCoroutine(GoToNextScene());
        } else {
            Debug.Log("Failed :(");
            //// Debug descriptor errors
            //foreach((Descriptor d, List<string> s) in descriptorErrors) {
            //    Debug.Log(d.ToString() + " signed as:");
            //    foreach (string error in s) {
            //        Debug.Log("\t" + error);
            //    }
            //}
            signingState = SigningState.Idle;
            OnPhraseFailed?.Invoke(this, new PhraseFailedEventArgs(stringErrors, descriptorErrors));
        }
    }

    private IEnumerator GoToNextScene() {
        yield return new WaitForSeconds(1f);
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings) {
            SceneManager.LoadSceneAsync(nextSceneIndex);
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
        if (context.phase == InputActionPhase.Started && signingState == SigningState.Idle) {
            _ = slrInputManager.TriggerRecognizerPhrase(phraseTaskSO.GetPhrase().Length, signingDuration, delayBetweenSigns);
            signingState = SigningState.Signing;
        }
    }

    public void OnReset(InputAction.CallbackContext context) {
        if (context.phase == InputActionPhase.Started && signingState == SigningState.Signing) {
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public SignSO[] GetPhrase() {
        return phraseTaskSO.GetPhrase();
    }

    public List<Descriptor> GetDescriptors() {
        return parser.GetDescriptors();
    }

    private void OnDestroy() {
        slrInputManager.OnSignStarted -= SLRInputManager_OnSignStarted;
        slrInputManager.OnSignRecognized -= SLRInputManager_OnSignRecognized;
        slrInputManager.OnPhraseStarted -= SLRInputManager_OnPhraseStarted;
        slrInputManager.OnPhraseCompleted -= SLRInputManager_OnPhraseCompleted;
    }

}
