using UnityEngine;
using Unity.Notifications.Android;
using UnityEngine.SceneManagement;

public class NotificationController : MonoBehaviour
{
    void Start()
    {
        // 在应用启动时检查是否是通过点击通知启动的
        var notificationIntentData = AndroidNotificationCenter.GetLastNotificationIntent();
        if (notificationIntentData != null)
        {
            // 点击通知启动，切换到SceneC
            SceneManager.LoadScene("SceneC");
        }
    }

    public void OnButtonPressed()
    {
        // 1. 创建Android通知通道（只需要创建一次）
        var channel = new AndroidNotificationChannel()
        {
            Id = "default_channel",
            Name = "Default Channel",
            Importance = Importance.Default,
            Description = "Generic notifications",
        };
        AndroidNotificationCenter.RegisterNotificationChannel(channel);

        // 2. 设置3秒后的本地通知
        var notification = new AndroidNotification();
        notification.Title = "返回到应用";
        notification.Text = "点击返回应用程序";
        notification.FireTime = System.DateTime.Now.AddSeconds(3); // 3秒后通知

        AndroidNotificationCenter.SendNotification(notification, "default_channel");

        // 3. 模拟应用切换到后台 (Android)
        Application.Quit(); // 对于Android，这会将应用程序切换到后台
    }
}
