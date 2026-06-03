using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MessageTypeManager : MonoBehaviour
{
    public GameObject interfaceA;
    public GameObject interfaceB;
    public TextMeshProUGUI tmpText1; // 第一个 TMP 文本字段
    public TextMeshProUGUI tmpText2; // 第二个 TMP 文本字段
    public TextMeshProUGUI tmpText3; // 两个选项的文本
    public TextMeshProUGUI tmpText4;

    public Button button1; // B 界面的第一个按钮
    public Button button2; // B 界面的第二个按钮

    private string selectedHexColor = "#F8493D"; // 选中时的颜色（十六进制）
    private string defaultHexColor = "#000000";  // 默认颜色（十六进制）

    // 切换到界面A，并更新 TMP 文本
    public void SwitchToA(string message1, string message2, bool isButton1)
    {
        // 更新 TMP 文本内容
        tmpText1.text = message1;
        tmpText2.text = message2;

        // 将十六进制颜色转换为 Color 并应用到文本
        Color selectedColor;
        Color defaultColor;
        if (ColorUtility.TryParseHtmlString(selectedHexColor, out selectedColor) &&
            ColorUtility.TryParseHtmlString(defaultHexColor, out defaultColor))
        {
            // 根据按钮选择设置文本颜色
            if (isButton1)
            {
                tmpText3.color = selectedColor;
                tmpText4.color = defaultColor;
            }
            else
            {
                tmpText3.color = defaultColor;
                tmpText4.color = selectedColor;
            }
        }
        else
        {
            Debug.LogWarning("无效的颜色代码：" + selectedHexColor + " 或 " + defaultHexColor);
        }
    }

    // 第一个按钮点击事件
    public void OnButton1Click()
    {
        // 跳转到界面A，并显示对应的消息，文本3变红色，文本4变黑色
        SwitchToA("即时", "即时", true);
    }

    // 第二个按钮点击事件
    public void OnButton2Click()
    {
        // 跳转到界面A，并显示对应的消息，文本3变黑色，文本4变红色
        SwitchToA("延时", "延时", false);
    }
}
