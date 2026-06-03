using UnityEngine;
using TMPro;  // 确保使用 TextMeshPro

public class ButtonSelectionManager : MonoBehaviour
{
    public TMP_Text selectedCountText;  // 引用 TextMeshPro 文本对象
    public GameObject[] buttons;        // 引用所有按钮的数组

    private bool[] buttonStates;        // 跟踪每个按钮的选中状态

    void Start()
    {
        buttonStates = new bool[buttons.Length];
        UpdateSelectedCount();
    }

    public void ToggleButton(int index)
    {
        if (index < 0 || index >= buttonStates.Length)
            return;

        buttonStates[index] = !buttonStates[index];  // 切换选中状态
        UpdateSelectedCount();
    }

    private void UpdateSelectedCount()
    {
        int count = 0;
        foreach (bool state in buttonStates)
        {
            if (state)
                count++;
        }

        selectedCountText.text = "已选择 " + count + " 集";
    }
}
