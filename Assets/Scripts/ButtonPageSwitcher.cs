using UnityEngine;
using UnityEngine.UI;

public class ButtonPageSwitcher : MonoBehaviour
{   
    public GameObject targetPage;  // 目标页面

    void Start()
    {
        // 确保目标页面初始状态是不可见的
        targetPage.SetActive(false);

        // 为按钮添加点击事件
        GetComponent<Button>().onClick.AddListener(SwitchPage);
    }

    void SwitchPage()
    {
        // 直接显示目标页面
        targetPage.SetActive(true);
    }
}
