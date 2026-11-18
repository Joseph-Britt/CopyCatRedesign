using TMPro;
using UnityEngine;

public class SignCountdownUI : MonoBehaviour {


    [SerializeField] private TextMeshProUGUI instructionText;
    [SerializeField] private TextMeshProUGUI countdownText;


    private float countdownTimer;
    private int signNumber;
    private string[] signingInstructions = {
        "Perform first sign",
        "Perform second sign",
        "Perform third sign",
        "Perform fourth sign",
        "Perform fifth sign",
        "Perform sixth sign",
        "Perform seventh sign",
        "Perform eighth sign",
        "Perform nineth sign",
        "Perform tenth sign",
    };


    private void Awake() {
        instructionText.gameObject.SetActive(true);
        countdownText.gameObject.SetActive(false);
        instructionText.text = "Press space to begin signing!";
    }

    private void Start() {
        GameManager.Instance.OnSignStarted += GameManager_OnSignStarted;
        GameManager.Instance.OnSignRecognized += GameManager_OnSignRecognized;
        GameManager.Instance.OnPhraseStarted += GameManager_OnPhraseStarted;
        GameManager.Instance.OnPhrasePassed += GameManager_OnPhrasePassed;
        GameManager.Instance.OnPhraseFailed += GameManager_OnPhraseFailed;
    }

    private void Update() {
        if (countdownTimer >= 0f) {
            countdownTimer -= Time.deltaTime;
            int countdownTime = Mathf.CeilToInt(countdownTimer);
            if (countdownTime > 0f) {
                string countdownString = "" + Mathf.CeilToInt(countdownTimer);
                countdownText.text = countdownString;
            }
        }
    }

    private void GameManager_OnSignStarted(object sender, float signingDuration) {
        if (signNumber > 10) {
            Debug.LogError("Add functionality for longer phrases");
        }
        instructionText.gameObject.SetActive(true);
        countdownText.gameObject.SetActive(true);
        instructionText.text = signingInstructions[signNumber++];
        countdownTimer = signingDuration;
    }

    private void GameManager_OnSignRecognized(object sender, string e) {
        //instructionText.gameObject.SetActive(false);
        countdownText.gameObject.SetActive(false);
    }

    private void GameManager_OnPhraseStarted(object sender, int e) {
        instructionText.gameObject.SetActive(false);
        signNumber = 0;
    }

    private void GameManager_OnPhrasePassed(object sender, System.EventArgs e) {
        instructionText.gameObject.SetActive(true);
        countdownText.gameObject.SetActive(false);
        instructionText.text = "Success!";
        countdownTimer = 0f;
    }

    private void GameManager_OnPhraseFailed(object sender, GameManager.PhraseFailedEventArgs e) {
        instructionText.gameObject.SetActive(true);
        countdownText.gameObject.SetActive(false);
        instructionText.text = "Press space to try again";
        countdownTimer = 0f;
    }

}
