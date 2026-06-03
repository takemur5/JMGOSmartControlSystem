using UnityEngine;
using System.Collections;

public class MessageManager : MonoBehaviour
{
    public CanvasGroup panel1, panel2, panel3;
    public GameObject object1, object2;
    public float fadeDuration = 0.3f;
    private Vector3 targetPosition = new Vector3(561.5f, 1541f, 0);

    void Start()
    {
        SetCanvasGroupVisible(panel1, false);
        SetCanvasGroupVisible(panel2, false);
        SetCanvasGroupVisible(panel3, false);
    }

    public void ShowPanels()
    {
        StartCoroutine(FadeIn(panel1));
        StartCoroutine(FadeIn(panel2));
        StartCoroutine(FadeIn(panel3));
    }

    public void SwitchToCanvas(CanvasGroup selectedPanel)
    {
        StartCoroutine(SwitchPanelsAndMove(selectedPanel));
    }

    private IEnumerator SwitchPanelsAndMove(CanvasGroup selectedPanel)
    {
        // 淡出所有面板
        yield return FadeOutAllPanels();

        // 向下移动对象
        yield return MoveObjectsDownSmoothly();

        // 淡入目标面板
        yield return FadeInAtPosition(selectedPanel, targetPosition);
    }

    private IEnumerator FadeIn(CanvasGroup canvasGroup)
    {
        canvasGroup.gameObject.SetActive(true);
        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 1f;
    }

    private IEnumerator FadeOutAllPanels()
    {
        // 并行淡出所有面板
        yield return StartCoroutine(FadeOut(panel1));
        yield return StartCoroutine(FadeOut(panel2));
        yield return StartCoroutine(FadeOut(panel3));
    }

    private IEnumerator FadeOut(CanvasGroup canvasGroup)
    {
        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        canvasGroup.alpha = 0f;
        canvasGroup.gameObject.SetActive(false);
    }

    private IEnumerator FadeInAtPosition(CanvasGroup canvasGroup, Vector3 position)
    {
        canvasGroup.transform.position = position;
        yield return FadeIn(canvasGroup);
    }

    private void SetCanvasGroupVisible(CanvasGroup canvasGroup, bool isVisible)
    {
        canvasGroup.alpha = isVisible ? 1f : 0f;
        canvasGroup.gameObject.SetActive(isVisible);
    }

    private IEnumerator MoveObjectsDownSmoothly()
    {
        float elapsedTime = 0f;
        Vector3 startPosition1 = object1.transform.position;
        Vector3 startPosition2 = object2.transform.position;
        Vector3 targetPosition1 = startPosition1 + new Vector3(0, -240, 0);
        Vector3 targetPosition2 = startPosition2 + new Vector3(0, -240, 0);

        while (elapsedTime < fadeDuration)
        {
            object1.transform.position = Vector3.Lerp(startPosition1, targetPosition1, elapsedTime / fadeDuration);
            object2.transform.position = Vector3.Lerp(startPosition2, targetPosition2, elapsedTime / fadeDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        object1.transform.position = targetPosition1;
        object2.transform.position = targetPosition2;
    }
}
