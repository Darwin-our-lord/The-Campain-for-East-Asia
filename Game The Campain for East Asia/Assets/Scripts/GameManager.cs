using UnityEngine;

public class GameManager : MonoBehaviour
{
    float deltaTime = 0f;

    void Update()
    {
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
    }

    void OnGUI()
    {
        float fps = 1f / deltaTime;

        GUI.Label(new Rect(10, 10, 200, 30), $"FPS: {Mathf.Ceil(fps)}");
    }
}
