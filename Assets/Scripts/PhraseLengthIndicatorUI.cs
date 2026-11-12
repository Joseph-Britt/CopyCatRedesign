using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class PhraseLengthIndicatorUI : MonoBehaviour {


    [SerializeField] private GameObject IndicatorTemplate;


    private Image[] indicators;


    private void Start() {
        SignSO[] phrase = GameManager.Instance.GetPhrase();
        indicators = new Image[phrase.Length];
        for (int i = 0; i < indicators.Length; i++) {
            GameObject indicatorObject = Instantiate(IndicatorTemplate, transform);
            indicators[i] = indicatorObject.GetComponent<Image>();
            indicatorObject.SetActive(true);
        }

        GameManager.Instance.OnPhraseStarted += GameManager_OnPhraseStarted;
        GameManager.Instance.OnPhrasePassed += GameManager_OnPhrasePassed;
        GameManager.Instance.OnPhraseFailed += GameManager_OnPhraseFailed;
    }

    private void GameManager_OnPhraseStarted(object sender, System.EventArgs e) {
        foreach (Image indicator in indicators) {
            indicator.color = Color.white;
        }
    }

    private void GameManager_OnPhrasePassed(object sender, System.EventArgs e) {
        foreach (Image indicator in indicators) {
            indicator.color = Color.green;
        }
    }

    private void GameManager_OnPhraseFailed(object sender, Dictionary<Descriptor, List<string>> errors) {
        for (int i = 0; i < indicators.Length; i++) {
            indicators[i].color = Color.green;
        }

        List<Descriptor> descriptors = GameManager.Instance.GetDescriptors();

        int index = 0;
        for (int i = 0; i < descriptors.Count; i++) {
            List<SignSO> description = descriptors[i].GetDescription();
            if (errors.TryGetValue(descriptors[i], out List<string> inputDescription)) {
                for (int j = 0; j < description.Count; j++) {
                    if (!description[j].label.Equals(inputDescription[j])) {
                        indicators[i + j].color = Color.red;
                    }
                }
            }
            index += descriptors.Count;
        }
    }

}
