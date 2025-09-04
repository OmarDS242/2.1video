using UnityEngine;

public class OpenLink : MonoBehaviour
{
    public void OpenGoogle()
    {
        Application.OpenURL("https://www.google.com");
    }

    public void OpenYouTube()
    {
        Application.OpenURL("https://www.youtube.com");
    }

    public void OpenUnity()
    {
        Application.OpenURL("https://unity.com");
    }
}