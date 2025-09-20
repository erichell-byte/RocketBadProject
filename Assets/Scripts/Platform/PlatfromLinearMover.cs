using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformLinearMover : MonoBehaviour
{
	[SerializeField] private float speed;
	[SerializeField] private Transform firstPoint;
	[SerializeField] private Transform secondPoint;
	[SerializeField] private Transform platform;

	private Vector3 currentPosition;
	private Vector3 targetPosition;
	private bool isActive;
	private bool toFirst;

	private void Awake()
	{
		isActive = true;
		toFirst = false;
		currentPosition = platform.position;
		targetPosition = secondPoint.position;
	}

	private void Update()
	{
		if (isActive)
		{
			Vector3 deltaPosition = targetPosition - platform.position;
			Vector3 movement = deltaPosition.normalized * speed * Time.deltaTime;
			
			platform.position += movement;
			
			if (Vector3.Distance(platform.position, targetPosition) < 0.1f)
			{
				targetPosition = targetPosition == secondPoint.position ? firstPoint.position : secondPoint.position;
			}
		}
	}
}
