using UnityEngine;
using UnityEngine.UI;
using System.Collections;
//原界面淡出

public class ButtonPageSwitcher2 : MonoBehaviour
{
    public GameObject targetPage;  // 目标页面
    public float fadeDuration = 1f;  // 渐变的持续时间

    private CanvasGroup currentCanvasGroup;

    void Start()
    {
        // 找到最近的带有CanvasGroup组件的父级对象
        currentCanvasGroup = GetComponentInParent<CanvasGroup>();

        // 检查是否成功找到CanvasGroup
        if (currentCanvasGroup == null)
        {
            Debug.LogError("找不到CanvasGroup组件，请确保当前按钮或其父级对象中有CanvasGroup组件。");
            return;
        }

        // 确保目标页面初始状态是可见的（但不影响当前页面的显示）
        targetPage.SetActive(false);
        GetComponent<Button>().onClick.AddListener(SwitchPage);
    }

    void SwitchPage()
    {
        if (currentCanvasGroup == null)
        {
            Debug.LogError("找不到CanvasGroup组件，无法执行页面切换。");
            return;
        }

        // 立即显示目标页面
        targetPage.SetActive(true);

        // 启动当前页面的渐出效果
        StartCoroutine(FadeOutCurrentPage());
    }

    private IEnumerator FadeOutCurrentPage()
    {
        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            currentCanvasGroup.alpha = Mathf.Lerp(1, 0, elapsedTime / fadeDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        currentCanvasGroup.alpha = 0;
        gameObject.transform.parent.gameObject.SetActive(false);  // 隐藏当前页面
    }
}
