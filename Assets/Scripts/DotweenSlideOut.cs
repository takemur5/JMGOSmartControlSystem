using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class DotweenSlideOut : MonoBehaviour
{
    public RectTransform panelA; // 界面A (RectTransform)
    public RectTransform panelB; // 界面B (RectTransform)
    public Button button; // 按钮

    private void Start()
    {
        // 初始化界面
        panelA.gameObject.SetActive(false); // 隐藏界面A
        panelB.gameObject.SetActive(true);  // 显示界面B

        // 按钮事件绑定
        button.onClick.AddListener(OnButtonClick);
    }

    private void OnButtonClick()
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
