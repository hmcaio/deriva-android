// SPDX-License-Identifier: GPL-3.0-or-later
using UnityEngine;

// Keeps a full screen RectTransform clear of notches and cutouts.
[RequireComponent(typeof(RectTransform))]
public class SafeArea : MonoBehaviour
{
    private Rect applied;
    private Vector2Int screen;

    void OnEnable()
    {
        Apply();
    }

    void Update()
    {
        // Rotating between the two landscape directions moves the cutout.
        if (Screen.safeArea != applied || Screen.width != screen.x || Screen.height != screen.y)
            Apply();
    }

    void Apply()
    {
        applied = Screen.safeArea;
        screen = new Vector2Int(Screen.width, Screen.height);

        var area = (RectTransform)transform;
        area.anchorMin = new Vector2(applied.xMin / screen.x, applied.yMin / screen.y);
        area.anchorMax = new Vector2(applied.xMax / screen.x, applied.yMax / screen.y);
        area.offsetMin = area.offsetMax = Vector2.zero;
    }
}
