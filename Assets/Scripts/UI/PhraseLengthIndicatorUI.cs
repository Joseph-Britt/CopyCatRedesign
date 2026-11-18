using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class PhraseLengthIndicatorUI : MonoBehaviour {


    [SerializeField] private GameObject indicatorParent;
    [SerializeField] private GameObject indicatorTemplate;


    private Image[] indicators;


    private void Start() {
        GameManager.Instance.OnPhraseStarted += GameManager_OnPhraseStarted;
        GameManager.Instance.OnPhrasePassed += GameManager_OnPhrasePassed;
        GameManager.Instance.OnPhraseFailed += GameManager_OnPhraseFailed;

        CreateIndicators(GameManager.Instance.GetPhrase().Length);
    }

    private void CreateIndicators(int phraseLength) {
        indicators = new Image[phraseLength];
        for (int i = 0; i < indicators.Length; i++) {
            GameObject indicatorObject = Instantiate(indicatorTemplate, indicatorParent.transform);
            indicators[i] = indicatorObject.GetComponent<Image>();
            indicatorObject.SetActive(true);
        }
    }

    private void GameManager_OnPhraseStarted(object sender, int phraseLength) {
        if (indicators == null || indicators.Length != phraseLength) {
            CreateIndicators(phraseLength);
        }
        foreach (Image indicator in indicators) {
            indicator.color = Color.white;
        }
    }

    private void GameManager_OnPhrasePassed(object sender, System.EventArgs e) {
        if (indicators == null) {
            return;
        }
        foreach (Image indicator in indicators) {
            indicator.color = Color.green;
        }
    }

    private void GameManager_OnPhraseFailed(object sender, GameManager.PhraseFailedEventArgs e) {
        if (indicators == null) {
            return;
        }

        SignSO[] signs = GameManager.Instance.GetPhrase();
        for (int i = 0; i < signs.Length; i++) {
            if (e.stringErrors.TryGetValue(signs[i], out string error)) {
                indicators[i].color = Color.red;
            } else {
                indicators[i].color = Color.green;
            }
        }
    }

    private void OnDestroy() {
        GameManager.Instance.OnPhraseStarted -= GameManager_OnPhraseStarted;
        GameManager.Instance.OnPhrasePassed -= GameManager_OnPhrasePassed;
        GameManager.Instance.OnPhraseFailed -= GameManager_OnPhraseFailed;
    }

}
