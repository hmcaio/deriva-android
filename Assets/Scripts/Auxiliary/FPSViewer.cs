// SPDX-License-Identifier: GPL-3.0-or-later
using UnityEngine;
using UnityEngine.UI;

// Frames per second, shown in development builds and the Editor only.
[RequireComponent(typeof(Text))]
public class FPSViewer : MonoBehaviour
{
    public float updateInterval = 0.5f;

    private Text text;
    private float elapsed;
    private int frames;

    void Awake()
    {
        text = GetComponent<Text>();

        if (!Debug.isDebugBuild)
            gameObject.SetActive(false);
    }

    void Update()
    {
        elapsed += Time.unscaledDeltaTime;
        frames++;

        if (elapsed < updateInterval)
            return;

        text.text = (frames / elapsed).ToString("F0") + " FPS";
        elapsed = 0f;
        frames = 0;
    }
}
