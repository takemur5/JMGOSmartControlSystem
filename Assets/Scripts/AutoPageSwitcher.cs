using UnityEngine;
using System.Collections; 

public class AutoPageSwitcher : MonoBehaviour
{
    public GameObject targetPage;  // 目标页面
    public float displayDuration = 1f;  // 当前页面展示的持续时间
    public float fadeDuration = 1f;  // 渐变的持续时间

    private CanvasGroup currentCanvasGroup;
    private CanvasGroup targetCanvasGroup;

    void Start()
    {
        // 获取当前页面的最近父物体的CanvasGroup组件
        currentCanvasGroup = GetComponentInParent<CanvasGroup>();

        // 获取目标页面的CanvasGroup组件
        targetCanvasGroup = targetPage.GetComponent<CanvasGroup>();

        // 确保目标页面初始状态是不可见的
        targetCanvasGroup.alpha = 0;
        targetPage.SetActive(false);

        // 开始延迟切换
        StartCoroutine(AutoSwitchPage());
    }

    private IEnumerator AutoSwitchPage()
    {
        // 等待指定的展示时间
        yield return new WaitForSeconds(displayDuration);

        // 启动渐出效果
        yield return StartCoroutine(FadeOutAndSwitch());
    }

    private IEnumerator FadeOutAndSwitch()
    {
        // 渐出当前页面
        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            currentCanvasGroup.alpha = Mathf.Lerp(1, 0, elapsedTime / fadeDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        currentCanvasGroup.alpha = 0;
        gameObject.SetActive(false);  // 隐藏当前页面

        // 激活目标页面并渐入
        targetPage.SetActive(true);
        elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            targetCanvasGroup.alpha = Mathf.Lerp(0, 1, elapsedTime / fadeDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        targetCanvasGroup.alpha = 1;
    }
}
