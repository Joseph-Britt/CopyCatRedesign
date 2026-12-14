using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TutorialUI : MonoBehaviour {


    [SerializeField] private TextMeshProUGUI instructionText;
    [SerializeField] private List<string> instructions;
    [SerializeField] private List<GameObject> visuals;


    private int instructionIndex;


    private void Awake() {
        instructionIndex = 0;
        instructionText.text = instructions[instructionIndex];
    }

    public void OnMoveRight(InputAction.CallbackContext context) {
        if (context.phase == InputActionPhase.Started) {
            if (visuals[instructionIndex] != null) {
                visuals[instructionIndex].SetActive(false);
            }

            instructionIndex++;
            if (instructionIndex >= instructions.Count) {
                SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex + 1);
                return;
            }
            instructionText.text = instructions[instructionIndex];
            
            if (visuals[instructionIndex] != null) {
                visuals[instructionIndex].SetActive(true);
            }
        }
    }

    public void OnMoveLeft(InputAction.CallbackContext context) {
        if (context.phase == InputActionPhase.Started) {
            if (visuals[instructionIndex] != null) {
                visuals[instructionIndex].SetActive(false);
            }

            instructionIndex = Mathf.Max(0, instructionIndex - 1);
            instructionText.text = instructions[instructionIndex];
            
            if (visuals[instructionIndex] != null) {
                visuals[instructionIndex].SetActive(true);
            }
        }
    }

}
