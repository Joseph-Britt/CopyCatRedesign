using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;

public class SLRBackupInput : MonoBehaviour {


    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TextMeshProUGUI resultText;


    public async Task<string> RequestInput() {
        ShowInputField();
        await inputField.onSubmit;
        HideInputField();
        string result = inputField.text.ToLower();
        resultText.text = result;
        inputField.text = "";
        return result;
    }

    private void ShowInputField() {
        inputField.gameObject.SetActive(true);
    }

    private void HideInputField() {
        inputField.gameObject.SetActive(false);
    }

}
