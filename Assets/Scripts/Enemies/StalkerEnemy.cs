using System.Collections;
using UnityEngine;

namespace RocketGameMechanics
{
	public class StalkerEnemy : Enemy
	{
		[SerializeField] protected float speed;
		[SerializeField] protected PlayerDetectorComponent _detectorComponent;
		
		private Transform playerPosition;
		private Transform enemyPosition;
		
		protected override void Start()
		{
			base.Start();
			_detectorComponent.OnPlayerDetected += PlayerDetected;
			enemyPosition = GetComponent<Transform>();
		}

		protected void PlayerDetected(Transform position)
		{
			playerPosition = position;
			StartCoroutine(FollowPlayer());
		}
		
		protected  virtual IEnumerator FollowPlayer()
		{
			while (Vector3.Distance(enemyPosition.position, playerPosition.position) > 0 && touchObject == null)
			{
				Vector3 deltaPosition = playerPosition.position - enemyPosition.position;
				Vector3 movement = deltaPosition.normalized * (speed * Time.deltaTime);

				enemyPosition.position += movement;
				yield return new WaitForSecondsRealtime(Time.deltaTime);
			}
		}
	}
}