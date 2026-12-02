/*
 	Deriva
	An experimental/contemplative game

	Copyright 2014 Caio Hideki Matsumoto (hmcaio@hotmail.com)

	This file is part of Deriva.

		Deriva is free software: you can redistribute it and/or modify
		it under the terms of the GNU General Public License as published by
		the Free Software Foundation, either version 3 of the License, or
		(at your option) any later version.

		Deriva is distributed in the hope that it will be useful,
		but WITHOUT ANY WARRANTY; without even the implied warranty of
		MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
		GNU General Public License for more details.

		You should have received a copy of the GNU General Public License
		along with Deriva.  If not, see <http://www.gnu.org/licenses/>.
 */

using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class SSMenu : MonoBehaviour
{
    #region FIELDS AND PROPERTIES

    public float showTime = 5f;
    [SerializeField] private Button cameraButton;

    //Raised by the camera button
    public static event Action ScreenshotRequested;

    private RectTransform area;
    private float offset;  //How far above its fully shown position the menu is, in canvas units
    private bool acceptInput;
    private CanvasGroup group;

    //At rest the lower third stays visible
    private float HiddenOffset
    {
        get { return area.rect.height * 2 / 3; }
    }

    #endregion


    public static SSMenu Instance { get; private set; }


    void Awake()
    {
        Instance = this;
        area = (RectTransform)transform;
        group = gameObject.AddComponent<CanvasGroup>();
        cameraButton.onClick.AddListener(TakeScreenshot);

        DisableMenu();
    }


    public void EnableMenu()
    {
        SetOffset(HiddenOffset);
        acceptInput = true;

        gameObject.SetActive(true);
        TouchInputManager.OnSwipe += ShowSSMenu;
    }

    public void DisableMenu()
    {
        TouchInputManager.OnSwipe -= ShowSSMenu;
        gameObject.SetActive(false);
    }

    //Hides the menu from a capture without stopping its slide and timer
    public void SetVisible(bool visible)
    {
        group.alpha = visible ? 1 : 0;
    }

    void SetOffset(float value)
    {
        offset = value;
        area.anchoredPosition = new Vector2(0, offset);
    }

    void ShowSSMenu(Touch startTouch, Touch endTouch, Swipe direction = Swipe.NONE)
    {
        //Only a swipe down from the top of the screen calls the menu
        if ((!direction.Equals(Swipe.DOWN)) || (startTouch.position.y < Screen.height * 0.75f))
            return;

        //If the menu is already visible ignore input
        if (!acceptInput)
            return;

        StartCoroutine(Show());  //Slide menu down
        StartCoroutine(Timer());  //Start the timer
    }

    IEnumerator Show()
    {
        acceptInput = false;

        //Slide the menu down
        while (offset > 1)
        {
            SetOffset(Mathf.Lerp(offset, 0, 5 * Time.deltaTime));
            yield return 0;
        }
        SetOffset(0);
    }

    IEnumerator Hide()
    {
        //Slide the menu up
        while (offset < HiddenOffset - 1)
        {
            SetOffset(Mathf.Lerp(offset, HiddenOffset, 6 * Time.deltaTime));
            yield return 0;
        }
        SetOffset(HiddenOffset);

        acceptInput = true;
    }

    IEnumerator Timer()
    {
        for (float t = 0; t < showTime; t += Time.deltaTime)
            yield return 0;

        StartCoroutine(Hide());
    }

    void TakeScreenshot()
    {
        //Capturing and saving belong to the listener, Screenshot
        ScreenshotRequested?.Invoke();
    }
}
