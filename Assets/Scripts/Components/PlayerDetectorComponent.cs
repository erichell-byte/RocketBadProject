using System;
using UnityEngine;

public class PlayerDetectorComponent : MonoBehaviour
{
	public Action<Transform> OnPlayerDetected;
	
	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			OnPlayerDetected?.Invoke(other.transform);
		}
	}
}
