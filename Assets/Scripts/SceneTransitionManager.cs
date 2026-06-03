using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionManager : MonoBehaviour
{
    // 停留时间（秒）
    public float delayBeforeTransition = 5f;

    // 目标场景的名字
    public string targetSceneName = "scene2";

    private void Start()
    {
        // 启动一个协程来等待指定的时间后进行场景跳转
        StartCoroutine(TransitionToNextScene());
    }

    private System.Collections.IEnumerator TransitionToNextScene()
    {
        // 等待指定的秒数
        yield return new WaitForSeconds(delayBeforeTransition);

        // 切换到目标场景
        SceneManager.LoadScene(targetSceneName);
    }
}
