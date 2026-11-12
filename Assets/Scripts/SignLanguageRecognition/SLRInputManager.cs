using Gtk.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class SLRInputManager : MonoBehaviour {


    public event EventHandler<string> OnSignRecognized;
    public event EventHandler<string[]> OnPhraseCompleted;


    //[SerializeField] public InteractiveSLR interactiveSLR;
    [SerializeField] private SignRecognizer recognizer;
    [SerializeField] private SLRBackupInput backupInput;


    private static string[] phrase;


    public async Awaitable TriggerRecognizerPhrase(int phraseLength = 3, float delay = 3f) {
        recognizer.gameObject.SetActive(true);
        recognizer.Clear();
        phrase = new string[phraseLength];
        for (int i = 0; i < phrase.Length; i++) {
            phrase[i] = await TriggerRecognizer(delay);
        }
        OnPhraseCompleted?.Invoke(this, phrase);
        phrase = null;
        recognizer.gameObject.SetActive(false);
    }

    public async Awaitable<string> TriggerRecognizer(float delay) {
        await Awaitable.WaitForSecondsAsync(delay);
        recognizer.Trigger();
        (string label, float score) = await recognizer.Recognized;
        if (label == SignRecognition.NoSign) {
            label = await backupInput.RequestInput();
            Debug.LogError("Recogition failed, triggering backup input: " + label);
        }
        if (label.Contains(':')) {
            label = label.Split(':')[1];
        }
        OnSignRecognized?.Invoke(this, label);
        return label;
    }

    public void Focus(string[] newVocab) => recognizer.Focus(newVocab);

}
