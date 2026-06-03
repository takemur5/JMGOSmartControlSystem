using UnityEngine;
using UnityEngine.UI;

public class ButtonPageSwitcher1 : MonoBehaviour
{   
    public GameObject targetPage;  // 目标页面

    void Start()
    {

        // 为按钮添加点击事件
        GetComponent<Button>().onClick.AddListener(SwitchPage);
    }

    void SwitchPage()
    {
        // 直接显示目标页面
        targetPage.SetActive(false);
    }
}
