using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class IntoTransform : MonoBehaviour
{
    public Button button1;          // 第一个按钮
    public Button button2;          // 第二个按钮
    public Canvas targetCanvas;     // 目标Canvas，切换到此Canvas
    public SendMessageToServer messageSender; 
    private bool button1Clicked = false;
    private bool button2Clicked = false;

    private void Start()
    {
        // 监听按钮点击事件
        button1.onClick.AddListener(OnButton1Click);
        button2.onClick.AddListener(OnButton2Click);

        // 确保开始时仅当前Canvas显示
        targetCanvas.gameObject.SetActive(false);
    }

    private void OnButton1Click()
    {
        button1Clicked = true;
        CheckBothButtonsClicked();
    }

    private void OnButton2Click()
    {
        button2Clicked = true;
        CheckBothButtonsClicked();
    }

    private void CheckBothButtonsClicked()
    {
        // 检查两个按钮是否都已点击过
        if (button1Clicked && button2Clicked)
        { if (messageSender != null)
            {
                messageSender.SendMessageToServer1("transform");
            }
            StartCoroutine(SwitchCanvasAfterDelay(5f));
        }
    }

    private IEnumerator SwitchCanvasAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        targetCanvas.gameObject.SetActive(true);
    }
}
