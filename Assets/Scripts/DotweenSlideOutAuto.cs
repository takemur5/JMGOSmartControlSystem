using UnityEngine;
using DG.Tweening;

public class DotweenSlideOutAuto : MonoBehaviour
{
    public RectTransform panelA; // 界面A (RectTransform)
    public RectTransform panelB; // 界面B (RectTransform)

    private void Start()
    {
        // 初始化界面
        panelA.gameObject.SetActive(false); // 隐藏界面A
        panelB.gameObject.SetActive(true);  // 显示界面B

        // 延时1秒后调用切换界面的函数
        Invoke("SwitchPanels", 1f);
    }

    private void SwitchPanels()
    {
        // 显示界面A
        panelA.gameObject.SetActive(true);

        // 设置界面B滑出的位置
        panelB.DOAnchorPos(new Vector2(1100, 0), 0.5f).OnComplete(() =>
        {
            // 动画完成后隐藏界面B
            panelB.gameObject.SetActive(false);
        });
    }
}
