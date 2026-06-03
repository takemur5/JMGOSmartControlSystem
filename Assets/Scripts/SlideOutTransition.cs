using UnityEngine;

public class SlideOutTransition : MonoBehaviour
{
    public GameObject pageA;  // 当前显示的界面A
    public GameObject pageB;  // 底下的界面B
    public float slideDuration = 0.5f;  // 界面滑动的持续时间

    private RectTransform rectTransformA;
    private Vector2 originalPositionA;
    private bool isTransitioning = false;

    void Start()
    {
        
    rectTransformA = pageA.GetComponent<RectTransform>();
    originalPositionA = rectTransformA.anchoredPosition;
    pageB.SetActive(false); // 确保 pageB 在开始时是隐藏的
    }

    public void OnBackButtonClicked()
    {
        if (!isTransitioning)
        {
            StartCoroutine(SlideOutPageA());
        }
    }

    private System.Collections.IEnumerator SlideOutPageA()
    {
        isTransitioning = true;
        float elapsedTime = 0f;
        Vector2 targetPosition = new Vector2((originalPositionA.x + rectTransformA.rect.width)*3, originalPositionA.y);

        pageB.SetActive(true);   // 显示B界面
        while (elapsedTime < slideDuration)
        {
            elapsedTime += Time.deltaTime;
            rectTransformA.anchoredPosition = Vector2.Lerp(originalPositionA, targetPosition, elapsedTime / slideDuration);
            yield return null;
        }

        rectTransformA.anchoredPosition = targetPosition;
        pageA.SetActive(false);  // 隐藏A界面
        isTransitioning = false;
    }
}
 