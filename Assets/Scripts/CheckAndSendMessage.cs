using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CheckAndSendMessage : MonoBehaviour
{
    public Button buttonA;                 // 按钮 A
    public Button buttonB;                 // 按钮 B
    public TextMeshProUGUI tmpTextField;   // TMP 文本字段
    public SendMessageToServer messageSender; // 发送消息的脚本引用

    private void Start()
    {
        // 监听按钮点击事件
        buttonA.onClick.AddListener(OnButtonAClick);
        buttonB.onClick.AddListener(OnButtonBClick);
    }

    private void OnButtonAClick()
    {
        // 检查文本字段内容是否为 "即时"
        if (tmpTextField.text == "即时")
        {
            // 如果为真，发送消息 "message1"
            if (messageSender != null)
            {
                messageSender.SendMessageToServer1("message1");
            }
        }
    }

    private void OnButtonBClick()
    {
        // 检查文本字段内容是否为 "即时"
        if (tmpTextField.text == "即时")
        {
            // 如果为真，发送消息 "message2"
            if (messageSender != null)
            {
                messageSender.SendMessageToServer1("message2");
            }
        }
    }
}
