using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class DotweenSlideOutwithpanel : MonoBehaviour
{
    public RectTransform panelA; // 界面A (RectTransform)
    public RectTransform panelB; // 界面B (RectTransform)
    public RectTransform panelC; // 界面C (RectTransform)
    public RectTransform panelD; // 界面D (RectTransform)
    public Button button; // 按钮

    public GameObject object1; // 第一个对象
    public GameObject object2; // 第二个对象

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

        // 设置滑动距离
        float slideDistance = 1100f;

        // 检测哪个panel可见，并对其执行滑出动画
        if (panelC.gameObject.activeSelf)
        {
            // 如果panelC可见，和panelB一起滑出
            panelB.DOAnchorPos(new Vector2(slideDistance, 0), 0.5f);
            panelC.DOAnchorPos(new Vector2(2200f, 1541f), 0.5f).OnComplete(() =>
            {
                panelB.gameObject.SetActive(false);
                panelC.gameObject.SetActive(false);
               // 如果锚点是 TopLeft，使用 anchoredPosition 来修改位置
object1.GetComponent<RectTransform>().anchoredPosition = new Vector2(194.5f, -293f);
object2.GetComponent<RectTransform>().anchoredPosition = new Vector2(194.5f, -372f);

            
            });
        }
        else if (panelD.gameObject.activeSelf)
        {
            // 如果panelD可见，和panelB一起滑出
            panelB.DOAnchorPos(new Vector2(slideDistance, 0), 0.5f);
            panelD.DOAnchorPos(new Vector2(2200f, 1541f), 0.5f).OnComplete(() =>
            {
                panelB.gameObject.SetActive(false);
                panelD.gameObject.SetActive(false);
                // 如果锚点是 TopLeft，使用 anchoredPosition 来修改位置
object1.GetComponent<RectTransform>().anchoredPosition = new Vector2(194.5f, -293f);
object2.GetComponent<RectTransform>().anchoredPosition = new Vector2(194.5f, -372f);

            
            });
        }
        else
        {
            // 如果没有panelC或panelD可见，只滑出panelB
            panelB.DOAnchorPos(new Vector2(slideDistance, 0), 0.5f).OnComplete(() =>
            {
                panelB.gameObject.SetActive(false);
            });
        }
    }
}
