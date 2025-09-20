using UnityEngine;

namespace RocketGameMechanics
{
	public class BulletEnemy : Enemy
	{
		[HideInInspector]
		public Rigidbody rb;

		private void Awake()
		{
			rb = GetComponent<Rigidbody>();
		}

		protected override void Start()
		{
			base.Start();
			Destroy(gameObject, 5f);
		}
	}
}