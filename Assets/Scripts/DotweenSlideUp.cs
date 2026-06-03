using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class DotweenSlideUp : MonoBehaviour
{
    public RectTransform interfaceA; // 界面A
    public RectTransform interfaceB; // 界面B
    public Button transitionButton; // 按钮

    private void Start()
    {
        // 初始时界面B不可见
        interfaceB.gameObject.SetActive(false);
        
        // 按钮点击事件
        transitionButton.onClick.AddListener(OnButtonClick);
    }

    private void OnButtonClick()
    {

        // 设置界面B的初始位置在右侧
        interfaceB.anchoredPosition = new Vector2(0, -2400);

         interfaceB.gameObject.SetActive(true);

        // 使用DOTween进行动画
        interfaceB.DOAnchorPos(Vector2.zero, 0.5f).OnComplete(() => 
        {
            // 动画完成后可以选择是否隐藏界面A
            interfaceA.gameObject.SetActive(false);
        });
    }
}
