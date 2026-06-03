using UnityEngine;
using DG.Tweening;

public class DotweenSlideInAuto : MonoBehaviour
{
    public RectTransform interfaceA; // 界面A
    public RectTransform interfaceB; // 界面B

    private void Start()
    {
        // 初始时界面B不可见
        interfaceB.gameObject.SetActive(false);

        // 延时1秒后切换界面
        Invoke("SwitchPanels", 1f);
    }

    private void SwitchPanels()
    {
        // 设置界面B的初始位置在右侧
        interfaceB.anchoredPosition = new Vector2(800, 0);

        // 显示界面B
        interfaceB.gameObject.SetActive(true);

        // 使用DOTween进行动画
        interfaceB.DOAnchorPos(Vector2.zero, 0.5f).OnComplete(() =>
        {
            // 动画完成后隐藏界面A
            interfaceA.gameObject.SetActive(false);
        });
    }
}
