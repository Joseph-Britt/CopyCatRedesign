using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class SLRInputManager : MonoBehaviour {


    public event EventHandler<string> OnWordRecognized;
    public event EventHandler<string[]> OnPhraseCompleted;


    [SerializeField] public InteractiveSLR interactiveSLR;
    [SerializeField] private SLRBackupInput backupInput;


    private static string[] phrase;


    public async Awaitable TriggerRecognizerPhrase(int phraseLength = 3, float delay = 3f) {
        phrase = new string[phraseLength];
        for (int i = 0; i < phrase.Length; i++) {
            phrase[i] = await TriggerRecognizerWord_Internal(delay);
        }
        OnPhraseCompleted?.Invoke(this, phrase);
        phrase = null;
    }

    private async Awaitable<string> TriggerRecognizerWord_Internal(float delay) {
        string result;
        if (interactiveSLR.isPipelineReady) {
            await Awaitable.WaitForSecondsAsync(delay);
            
            result = interactiveSLR.TriggerRecognizer();
            if (result == null) {
                Debug.LogWarning("Pipeline was ready, but result was null => resorting to manual input");
                result = await backupInput.RequestInput();
            }
        } else {
            Debug.LogWarning("Pipeline was not ready => resorting to manual input");
            result = await backupInput.RequestInput();
        }
        OnWordRecognized?.Invoke(this, result);
        return result;
    }

    public string[] UpdateVocab(string[] newVocab) {
        string[] oldVocab = interactiveSLR.signs;
        interactiveSLR.signs = newVocab;
        return oldVocab;
    }

}
