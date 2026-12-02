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
using UnityEngine.UI;

public class TouchTut : MonoBehaviour
{
    public static TouchTut Instance { get; private set; }


    void Awake()
    {
        Instance = this;

        image = GetComponent<RawImage>();
        area = (RectTransform)transform;
        screen = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        image.color = Color.clear;
    }


    #region FIELDS AND PROPERTIES

    public Color originalColor;
    public GameObject trailPrefab;

    private const float tutTime = 5f;
    private const float margin = 5f;  //In canvas units, as the 2014 pixels on a 480 high screen
    //Circle widths, as fractions of the screen width
    private const float restWidth = 1f / 10, pulseWidth = 1f / 6, heldWidth = 1f / 5;
    private delegate void VisualBehaviour();
    private VisualBehaviour visBehaviour;
    private float smoothing = 0.75f;
    private Color destColor;
    private float width, destWidth;
    private PlayerControl playerControl;
    private bool isFading = true;
    private bool isTouching = false;
    public bool IsTouching
    {
        get { return isTouching; }
    }
    private GameObject trail;
    private RawImage image;
    private RectTransform area, screen;

    #endregion


    void Start()
    {
        image.color = Color.clear;
        width = destWidth = restWidth;
    }

    //Bottom right, around a center that stays put while the circle changes size
    void LateUpdate()
    {
        float screenWidth = screen.rect.width;
        float center = margin + screenWidth * heldWidth / 2;
        area.sizeDelta = Vector2.one * (width * screenWidth);
        area.anchoredPosition = new Vector2(-center, center);
    }

    bool Contains(Vector2 point)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(area, point, null);
    }

    public void Show()
    {
        gameObject.SetActive(true);  //Ensure the GameObject is enabled

        //visBehaviour = Pulsate;  //The initial visual behaviour is to pulsate

        //TouchInputManager.OnHold += WaitForFirstTouch;
        //TouchInputManager.OnDrag += WaitForFirstTouch;
        //TouchInputManager.OnTouchUp += OnTouchUpHandler;

        StartCoroutine(FadeIn());  //Fade in effect
    }

    public void ShowLoad()
    {
        gameObject.SetActive(true);

        TouchInputManager.OnHold += OnTouchingHandler;
        TouchInputManager.OnDrag += OnTouchingHandler;
        TouchInputManager.OnTouchUp += OnTouchUpHandler;
    }

    public void HideLoad()
    {
        TouchInputManager.OnHold -= OnTouchingHandler;
        TouchInputManager.OnDrag -= OnTouchingHandler;
        TouchInputManager.OnTouchUp -= OnTouchUpHandler;

        gameObject.SetActive(false);
    }

    void OnDisable()
    {
        TouchInputManager.OnHold -= OnTouchingHandler;
        TouchInputManager.OnDrag -= OnTouchingHandler;
        TouchInputManager.OnTouchUp -= OnTouchUpHandler;
    }

    IEnumerator FadeIn()
    {
        isFading = true;
        destColor = originalColor;
        destColor.a = 0.25f;
        while (Mathf.Abs(image.color.a - destColor.a) > 0.01f)  //The fade effect
        {
            image.color = Color.Lerp(image.color, destColor, smoothing * Time.deltaTime);
            yield return 0;
        }
        //destColor = circleColor;
        image.color = destColor;
        destColor = originalColor;
        destWidth = heldWidth;
        isFading = false;

        visBehaviour = Pulsate;  //The initial visual behaviour is to pulsate

        TouchInputManager.OnHold += WaitForFirstTouch;
        TouchInputManager.OnDrag += WaitForFirstTouch;
    }

    void Update()
    {
        if (isFading)
            return;

        if (visBehaviour != null)
            visBehaviour();
    }

    void Pulsate()
    {
        //Make a pulsing animation to catch the player's attention and induce him/her to touch the tutorial
        width = Mathf.Lerp(restWidth, pulseWidth, Mathf.PingPong(Time.time, 1f) / 1f);
    }

    void WaitForFirstTouch(Touch touch)
    {
        if (Contains(touch.position))  //Check if the touch was inside the tutorial
        {
            visBehaviour = Smooth;  //Change to smoothly expand and shrink with touch behaviour

            //Change handlers
            TouchInputManager.OnHold -= WaitForFirstTouch;
            TouchInputManager.OnDrag -= WaitForFirstTouch;

            TouchInputManager.OnHold += OnTouchingHandler;
            TouchInputManager.OnDrag += OnTouchingHandler;
            TouchInputManager.OnTouchUp += OnTouchUpHandler;
        }
    }

    void Smooth()
    {
        if (Mathf.Abs(image.color.a - destColor.a) > 0.01f)
        {
            image.color = Color.Lerp(image.color, destColor, 4f * smoothing * Time.deltaTime);
            width = Mathf.Lerp(width, destWidth, 4f * smoothing * Time.deltaTime);
        }
    }

    void OnTouchingHandler(Touch touch)
    {
        if (Contains(touch.position))  //Touching inside the tutorial
        {
            isTouching = true;
            destColor = originalColor;
            destWidth = heldWidth;
        }
        else  //Touching outside the tutorial
        {
            //Change flag
            isTouching = false;
            destColor = originalColor;
            destColor.a = 0.25f;
            destWidth = restWidth;
        }
    }

    void OnTouchUpHandler(Touch touch)
    {
        //Change flag
        isTouching = false;
        destColor = originalColor;
        destColor.a = 0.25f;
        destWidth = restWidth;
    }

    public void ChangeToStep2()
    {
        TouchInputManager.OnHold -= OnTouchingHandler;
        TouchInputManager.OnDrag -= OnTouchingHandler;
        TouchInputManager.OnTouchUp -= OnTouchUpHandler;

        visBehaviour = null;

        StartCoroutine(FadeOut(() => { Destroy(gameObject); }));
        //StartCoroutine(ShootTrail());
    }

    IEnumerator ShootTrail()
    {
        float h, v;
        trail = Instantiate(trailPrefab, Vector3.zero, Quaternion.identity) as GameObject;
        trail.transform.parent = Camera.main.transform;

        for (int i = 0; i < 20; i++)
        {
            //Reset to starting position
            trail.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(area.position.x, area.position.y, 10));

            //Reactivate trail
            trail.SetActive(true);

            //Randomize horizontal and vertical final coefficients
            h = Random.Range(0.5f, 5);
            v = Random.Range(0.5f, 5);

            //Translate
            for (float t = 0; t < 1.25f; t += Time.deltaTime)
            {
                trail.transform.position +=
                    (-trail.transform.right * Mathf.Lerp(1, h, t)
                    + trail.transform.up * Mathf.Lerp(1, v, t)) * Time.deltaTime;

                yield return 0;
            }

            //Deactivate trail to make it invisible until it is repositioned
            trail.SetActive(false);

            //Wait some time before shooting another trail. This wait time has to be longer than the trail lifespan
            yield return new WaitForSeconds(2f);
        }

        Destroy(trail);
        Destroy(gameObject);
    }

    IEnumerator FadeOut(CallBackMethod callback)
    {
        isFading = true;
        destColor = Color.clear;
        while (Mathf.Abs(image.color.a - destColor.a) > 0.01f)  //The fade effect
        {
            image.color = Color.Lerp(image.color, destColor, smoothing * Time.deltaTime);
            yield return 0;
        }
        image.color = destColor;
        isFading = false;

        if (callback != null)
            callback();
    }
}
