using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ObjectMover : MonoBehaviour
{
    public RectTransform objectToMove; // 需要移动的object
    public Button button1;             // 第一个按钮
    public Button button2;             // 第二个按钮
    public Button button3;             // 第三个按钮
    public float moveDuration = 0.5f;  // 平滑移动的时间

    private void Start()
    {
        // 为按钮添加点击事件监听器
        button1.onClick.AddListener(() => MoveObjectTo(new Vector2(55, -42.5f)));
        button2.onClick.AddListener(() => MoveObjectTo(new Vector2(165, -42.5f)));
        button3.onClick.AddListener(() => MoveObjectTo(new Vector2(274, -42.5f)));
    }

    private void MoveObjectTo(Vector2 targetPosition)
    {
        // 使用DoTween的DOAnchorPos方法实现平滑移动
        objectToMove.DOAnchorPos(targetPosition, moveDuration).SetEase(Ease.OutQuad);
    }
}
