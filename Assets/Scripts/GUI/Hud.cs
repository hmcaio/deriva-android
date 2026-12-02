// SPDX-License-Identifier: GPL-3.0-or-later
using UnityEngine;
using UnityEngine.UI;

// Root of the persistent uGUI canvas that replaces the 2014 GUITexture and OnGUI interface.
public class Hud : MonoBehaviour
{
    public static Hud Instance { get; private set; }

    [SerializeField] private RawImage fader;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Takes a 2014 GUITexture color; the fader's material applies the 2x.
    public void SetFade(Color color)
    {
        fader.color = color;
        fader.enabled = color.a > 0f;
    }
}
