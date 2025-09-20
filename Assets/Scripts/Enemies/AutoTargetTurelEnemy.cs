using System;
using UnityEngine;

namespace DefaultNamespace
{
	public class AutoTargetTurelEnemy : TurelEnemy
	{
		[SerializeField] private PlayerDetectorComponent _detectorComponent;

		private void Awake()
		{
			_detectorComponent.OnPlayerDetected += SetTarget;
			isCanShot = false;
			
		}

		private void OnDestroy()
		{
			_detectorComponent.OnPlayerDetected -= SetTarget;
		}

		private void SetTarget(Transform player)
		{
			target = player;
			isCanShot = true;
		}
	}
}