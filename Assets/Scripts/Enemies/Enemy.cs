using System;
using System.Collections;
using UnityEngine;

namespace RocketGameMechanics
{
	public class Enemy : MonoBehaviour
	{
		[SerializeField] protected ParticleSystem playerCollisionVFX;
		
		protected MeshRenderer enemyMeshRenderer;
		protected Collider solidCollider;
		protected IEnumerator touchObject;

		protected virtual void Start()
		{
			enemyMeshRenderer = GetComponent<MeshRenderer>();
			solidCollider = GetComponent<Collider>();
		}

		protected void OnCollisionEnter(Collision collision)
		{
			if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("BadWall"))
			{
				touchObject = TouchObjectProcess(collision);
				StartCoroutine(touchObject);
			}
		}
		
		private IEnumerator TouchObjectProcess(Collision collision)
		{
			playerCollisionVFX.transform.position = collision.contacts[0].point;
			playerCollisionVFX.gameObject.SetActive(true);
			enemyMeshRenderer.enabled = false;
			solidCollider.enabled = false;
			yield return new WaitForSecondsRealtime(2f);
			Destroy(gameObject);
		}
	}
}