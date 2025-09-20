using System.Collections.Generic;
using RocketGameMechanics;
using UnityEngine;

public class TurelEnemy : Enemy
{
    [SerializeField] private List<Transform> shotPoint;
    
    [SerializeField] protected Transform target;
    [SerializeField] protected BulletEnemy bullet;
    [SerializeField] protected float frequency;
    [SerializeField] protected float force;
    
    protected bool isCanShot = true;

    private float currentTime;
    private Vector3 shotDirection;

    protected override void Start()
    {
        base.Start();
    }
    
    void Update()
    {
        if (isCanShot)
        {
            currentTime += Time.deltaTime;

            if (currentTime >= frequency)
            {
                shotDirection = target.position - transform.position;
                Shot();
                currentTime = 0;
            }
        }
    }

    private void Shot()
    {
        BulletEnemy bullet = Instantiate(this.bullet);
        var randomPosition = shotPoint[Random.Range(0, shotPoint.Count)].position;
        bullet.transform.position = randomPosition + shotDirection.normalized;
        bullet.transform.rotation = Quaternion.identity;
        bullet.rb.AddForce(shotDirection.normalized * force, ForceMode.Impulse);
    }
}
