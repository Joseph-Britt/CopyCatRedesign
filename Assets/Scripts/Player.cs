using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour {


    [SerializeField] private InteractiveSLR interactiveSLR;
    [SerializeField] private SLRBackupInput backupInput;


    private async void TriggerRecognizerPhrase(int signs = 1, float delay = 3f) {
        await Awaitable.WaitForSecondsAsync(delay);
        await TriggerRecognizer();
        if (signs > 1) {
            TriggerRecognizerPhrase(signs - 1, delay);
        }
    }


    private async Awaitable TriggerRecognizer() {
        string result = interactiveSLR.TriggerRecognizer();
        if (result == null) {
            Debug.Log("Result was null; resorting to manual backup input");
            result = await backupInput.RequestInput();
        }
        Debug.Log("Result: " + result);
    }


    public void OnTriggerRecognizer(InputAction.CallbackContext context) {
        if (context.phase == InputActionPhase.Started) {
            //TriggerRecognizer();
            TriggerRecognizerPhrase(signs: 3, delay: 3f);
        }
    }

}
