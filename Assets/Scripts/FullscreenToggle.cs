using UnityEngine;

public class FullscreenToggle : MonoBehaviour
{
    private const int TARGET_WIDTH = 1920;
    private const int TARGET_HEIGHT = 1080;

    void Start()
    {
        // Ép mở game ở chế độ cửa sổ 1920x1080 ngay khi khởi chạy
        Screen.SetResolution(TARGET_WIDTH, TARGET_HEIGHT, FullScreenMode.Windowed);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F11))
        {
            ToggleFullscreen();
        }
    }

    public void ToggleFullscreen()
    {
        bool isCurrentlyFullscreen = Screen.fullScreenMode != FullScreenMode.Windowed;

        if (isCurrentlyFullscreen)
        {
            // Quay về cửa sổ 1920x1080
            Screen.SetResolution(TARGET_WIDTH, TARGET_HEIGHT, FullScreenMode.Windowed);
        }
        else
        {
            // Lên Fullscreen nhưng giữ nguyên độ phân giải 1920x1080 (ExclusiveFullScreen giúp GPU giữ đúng khung 16:9)
            Screen.SetResolution(TARGET_WIDTH, TARGET_HEIGHT, FullScreenMode.ExclusiveFullScreen);
        }
    }
}