using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoseUI : MonoBehaviour
{
    [SerializeField] private float showButtonsWaitTime = 2f;
    [SerializeField] private float buttonsFadeInTime = 0.5f;
    [SerializeField] private CanvasGroup _canvasGroup;
    
    private void OnEnable()
    {
        StartCoroutine(FadeIn());
    }

    private void Awake()
    {
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
    }

    private IEnumerator FadeIn()
    {
        yield return new WaitForSeconds(showButtonsWaitTime);
        
        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(buttonsFadeInTime, 0.01f))
        {
            _canvasGroup.alpha = t;
            yield return null;
        }
        
        _canvasGroup.interactable = true;
    }
    
    public void RESTART() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    public void QUITGAME() => Application.Quit();
}
