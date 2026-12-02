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

using System.Collections;
using UnityEngine;

public class SSMenu : MonoBehaviour
{
    #region FIELDS AND PROPERTIES

    public Texture txtBG, txtBtn;
    public float showTime = 5f;

    private bool showing;
    private Rect menuBg;
    private int menuWidth;
    private int menuHeight;
    private int parcialHeight;
    private int btnWidth;
    private bool acceptInput;

    #endregion


    #region PERSISTENT SINGLETON STUFF

    //Private reference only this class can access
    private static SSMenu instance;

    //Public reference the other classes will use
    public static SSMenu Instance
    {
        get
        {
            //If instance hasn't been set yet, grab it from the scene
            //This will only happen the first time this reference is used
            if (instance == null)
                instance = GameObject.FindAnyObjectByType<SSMenu>();

            //Tells Unity not to destroy this object when loading a new scene
            DontDestroyOnLoad(instance.gameObject);

            return instance;
        }
    }


    void Awake()
    {
        if (instance == null)
        {
            //If I am the first instance, make me the singleton
            instance = this;
            DontDestroyOnLoad(this);
        }
        else
        {
            //If a singleton already exists and you find another reference in scene, destroy it!
            if (this != instance)
                Destroy(this.gameObject);
        }

        //Adapting to different screen sizes
        menuHeight = Screen.height * 9 / 40;
        menuWidth = (int)(txtBG.width * ((float)menuHeight / txtBG.height));  //Make witdh proportional to height
        parcialHeight = menuHeight * 2 / 3;
        btnWidth = parcialHeight - 15;

        DisableMenu();
    }

    #endregion


    public void EnableMenu()
    {
        menuBg = new Rect((Screen.width - menuWidth) / 2, -parcialHeight, menuWidth, menuHeight);
        showing = true;
        acceptInput = true;

        gameObject.SetActive(true);
        TouchInputManager.OnSwipe += ShowSSMenu;
    }

    public void DisableMenu()
    {
        TouchInputManager.OnSwipe -= ShowSSMenu;
        gameObject.SetActive(false);
    }

    void OnGUI()
    {
        if (!showing)
            return;

        //Draw menu background
        GUI.DrawTexture(menuBg, txtBG);

        //Screenshot button
        if (GUI.Button(new Rect(15, menuBg.y + 5, btnWidth, btnWidth), txtBtn))
            TakeScreenshot();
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
        //showing = true;
        acceptInput = false;

        //Slide the menu down
        while (menuBg.y < -1)
        {
            menuBg.y = Mathf.Lerp(menuBg.y, 0, 5 * Time.deltaTime);
            yield return 0;
        }
        menuBg.y = 0;
    }

    IEnumerator Hide()
    {
        //Slide the menu up
        while (menuBg.y > -parcialHeight + 1)
        {
            menuBg.y = Mathf.Lerp(menuBg.y, -parcialHeight, 6 * Time.deltaTime);
            yield return 0;
        }
        menuBg.y = -parcialHeight;

        //showing = false;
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
        // TODO(F006): capture and save to the gallery.
    }
}
