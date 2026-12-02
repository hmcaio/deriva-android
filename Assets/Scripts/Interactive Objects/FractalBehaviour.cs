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


using System.Collections.Generic;
using UnityEngine;

public class FractalBehaviour : MonoBehaviour, IColorListener
{
    private List<AreaTrigger> triggers;
    public bool isFlocking = false;
    public bool IsFlocking
    {
        get { return isFlocking; }
        set
        {
            isFlocking = value;
        }
    }
    //2014 added 0.2 N in each of its 45 frames a second, which the next physics step applied
    const float FLOCK_FORCE = 0.2f, FPS_2014 = 45f;
    private Vector3 dest;
    private Rigidbody body;
    private Renderer rend;
    private Light glow;
    public Vector3 DestPos
    {
        set { dest = value; }
    }
    public float
        intensityBase = 1f,
        intensityVar = 2f,
        rangeBase = 20f,
        rangeVar = 100f;


    void Awake()
    {
        body = GetComponent<Rigidbody>();
        rend = GetComponent<Renderer>();
        glow = GetComponent<Light>();
    }

    void Start()
    {
        triggers = new List<AreaTrigger>();
    }

    void OnEnable()
    {
        AudioManager.Instance.AddListener(this, 0);
    }

    void OnDisable()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.RemoveListener(this, 0);
    }

    void FixedUpdate()
    {
        if (!isFlocking)
            return;

        //Move towards the destination
        float force = FLOCK_FORCE * FPS_2014 * Time.fixedDeltaTime;
        body.AddForce((dest - transform.position).normalized * force, ForceMode.Force);
    }

    public void OnColorUpdatedHandler(Color color, float value)
    {
        rend.material.SetColor("_FractalColor", color);
        if (glow != null)
        {
            color.a = glow.color.a;
            glow.color = color;
            // The 2014 pipeline doubled light intensity; the settings keep the 2014 values.
            glow.intensity = 2f * (intensityBase + intensityVar * value);
            glow.range = rangeBase + rangeVar * value;
        }
    }

    public void Add(AreaTrigger trigger)
    {
        triggers.Add(trigger);
    }

    public void Remove(AreaTrigger trigger)
    {
        triggers.Remove(trigger);
        if (triggers.Count == 0)
            FractalMan.Instance.Respawn(gameObject);
    }
}
