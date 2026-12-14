using Gtk.Unity;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class SLRInputManager : MonoBehaviour {


    // Sign events
    public event EventHandler<float> OnSignStarted;
    public event EventHandler<string> OnSignRecognized;
    // Phrase events
    public event EventHandler<int> OnPhraseStarted;
    public event EventHandler<string[]> OnPhraseCompleted;


    //[SerializeField] public InteractiveSLR interactiveSLR;
    [SerializeField] private SignRecognizer recognizer;
    [SerializeField] private SLRBackupInput backupInput;


    private static string[] phrase;


    public async Awaitable TriggerRecognizerPhrase(int phraseLength = 3, float signingDuration = 3f, float delayBetweenSigns = 0f) {
        OnPhraseStarted?.Invoke(this, phraseLength);
        recognizer.gameObject.SetActive(true);
        // Wait for camera to turn on
        await Awaitable.WaitForSecondsAsync(1f);
        recognizer.Clear();
        phrase = new string[phraseLength];
        for (int i = 0; i < phrase.Length; i++) {
            phrase[i] = await TriggerRecognizerAfterDelay(signingDuration);
            if (i < phrase.Length - 1) {
                await Awaitable.WaitForSecondsAsync(delayBetweenSigns);
                recognizer.Clear();
            }
        }
        OnPhraseCompleted?.Invoke(this, phrase);
        phrase = null;
        recognizer.gameObject.SetActive(false);
    }

    public async Awaitable<string> TriggerRecognizerAfterDelay(float delay = 3f) {
        OnSignStarted?.Invoke(this, delay);
        if (delay > 0f) {
            await Awaitable.WaitForSecondsAsync(delay);
        }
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
