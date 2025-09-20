using RocketGameMechanics;
using UnityEngine;

public class CirclingEnemy : Enemy
{
    [SerializeField] private Transform center;
    [SerializeField] private float speed;

    private float radius;

    protected override void Start()
    {
        base.Start();
        radius = Vector3.Distance(transform.position, center.position);
    }

    private void Update()
    {
        float angle = Time.time * speed;
        
        Vector3 position = center.position + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0);
        
        transform.position = position;
    }
}
