using UnityEngine;

public class PopupManagerDelay : MonoBehaviour
{
    // 弹窗淡入时间（秒）
    public float fadeInDuration = 0.2f;

    // 弹窗显示时间（秒）改为5秒
    public float displayDuration = 4f;

    // 淡出效果的持续时间（秒）
    public float fadeOutDuration = 0.2f;

    // 控制弹窗是否显示
    private bool isPopupVisible = false;

    // 弹窗的 CanvasGroup
    private CanvasGroup canvasGroup;

    private void Start()
    {
        // 获取 CanvasGroup 组件
        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            Debug.LogError("没有找到 CanvasGroup 组件！");
            return;
        }

        // 确保弹窗开始时是隐藏的
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    // 显示弹窗
    public void ShowPopup()
    {
        if (!isPopupVisible)
        {
            isPopupVisible = true;
            // 点击按钮后延迟1秒再显示弹窗
            StartCoroutine(ShowPopupWithDelay(1f));
        }
    }

    // 延迟显示弹窗的协程
    private System.Collections.IEnumerator ShowPopupWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        StartCoroutine(FadeInPopup());
    }

    // 协程实现弹窗淡入效果
    private System.Collections.IEnumerator FadeInPopup()
    {
        float fadeInTime = 0f;
        while (fadeInTime < fadeInDuration)
        {
            fadeInTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, fadeInTime / fadeInDuration);
            yield return null;  // 等待一帧
        }

        // 确保完全可见
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        // 启动一个协程来自动隐藏弹窗
        StartCoroutine(HidePopupAfterDelay());
    }

    // 协程在指定时间后淡出并隐藏弹窗
    private System.Collections.IEnumerator HidePopupAfterDelay()
    {
        // 等待指定的显示时间
        yield return new WaitForSeconds(displayDuration);

        // 开始淡出效果
        float fadeOutTime = 0f;
        while (fadeOutTime < fadeOutDuration)
        {
            fadeOutTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, fadeOutTime / fadeOutDuration);
            yield return null;  // 等待一帧
        }

        // 确保完全透明并禁用交互
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        isPopupVisible = false;
    }
}
