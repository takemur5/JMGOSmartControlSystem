using UnityEngine;
using UnityEngine.UI;

public class MultiSelectButtonManager : MonoBehaviour
{
    public Button[] buttons; // 将所有的按钮放在一个数组中
    private Color normalColor = Color.white;
    private Color selectedColor = Color.gray;

    private void Start()
    {
        // 为每个按钮添加一个点击事件监听器
        foreach (Button button in buttons)
        {
            button.onClick.AddListener(() => OnButtonClicked(button));
        }
    }

    // 当按钮被点击时调用
    private void OnButtonClicked(Button clickedButton)
    {
        // 检查按钮的当前颜色并切换
        ColorBlock colors = clickedButton.colors;
        if (clickedButton.image.color == normalColor)
        {
            // 如果是正常状态，设置为选中颜色
            clickedButton.image.color = selectedColor;
        }
        else
        {
            // 如果是选中状态，设置为正常颜色
            clickedButton.image.color = normalColor;
        }
    }
}
