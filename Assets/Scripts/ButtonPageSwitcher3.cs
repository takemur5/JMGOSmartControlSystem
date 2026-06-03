using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ButtonPageSwitcher3 : MonoBehaviour
{
    public GameObject pageA;  // 当前页面A
    public GameObject pageB;  // 目标页面B
    public float slideDuration = 0.5f;  // 滑动持续时间

    private RectTransform rectTransformB;
    private Vector2 offScreenPosition; // 离屏位置

    void Start()
    {
        rectTransformB = pageB.GetComponent<RectTransform>();
        offScreenPosition = new Vector2(390, 422); // 右侧离屏位置
        rectTransformB.position = offScreenPosition; // 确保B页面初始在右侧
        pageB.SetActive(false); // 确保B页面在开始时是隐藏的
        GetComponent<Button>().onClick.AddListener(SwitchPage);
    }

    void SwitchPage()
    {
        if (!pageB.activeSelf) // 确保页面B未激活
        {
            pageB.SetActive(true); // 显示B页面
            rectTransformB.position = offScreenPosition; // 设置到离屏位置
            rectTransformB.DOAnchorPos(Vector2.zero, slideDuration).SetEase(Ease.OutCubic); // 滑入到屏幕中
            pageA.SetActive(false); // 隐藏A页面
        }
    }
}
