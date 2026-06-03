using UnityEngine;
using TMPro;  // 引入TextMeshPro的命名空间
using UnityEngine.UI;

public class SearchHandler : MonoBehaviour
{
    public TMP_InputField inputField;  // 用户输入框
    public Button searchButton;        // 搜索按钮
    public TMP_Text messageText;       // 提示信息文本 (使用TMP_Text)
    public GameObject targetPage;      // 目标页面

    void Start()
    {
        // 为搜索按钮添加点击事件监听器
        searchButton.onClick.AddListener(OnSearchButtonClick);
        // 隐藏提示信息
        messageText.text = "";
    }

    // 当点击搜索按钮时调用
    void OnSearchButtonClick()
    {
        // 获取用户输入的内容
        string userInput = inputField.text;

        // 检查用户输入是否为 "小猪佩奇"
        if (userInput == "小猪佩奇")
        {
            // 隐藏当前画布，显示目标画布
            gameObject.transform.parent.gameObject.SetActive(false);
            targetPage.SetActive(true);
        }
        else
        {
            // 显示提示信息
            messageText.text = "这不是小朋友想看的视频哦";
        }
    }
}
