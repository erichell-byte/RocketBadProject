using System;
using System.Collections;
using System.Collections.Generic;
using RocketGameMechanics;
using UnityEngine;

public class PatrolStalkerEnemy : StalkerEnemy
{
    [SerializeField] private float timeToStalker;
    [SerializeField] private List<Transform> pointToPatrol;

    private bool isPatrolling;
    private int currentIndex;
    private Vector3 targetPosition;

    private void Awake()
    {
        targetPosition = pointToPatrol[0].position;
        isPatrolling = true;
    }

    private void Update()
    {
        if (isPatrolling)
        {
            Vector3 deltaPosition = targetPosition - transform.position;
            Vector3 movement = deltaPosition.normalized * speed * Time.deltaTime;
			
            transform.position += movement;
			
            if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
            {
                currentIndex = currentIndex + 1 == pointToPatrol.Count ? 0 : currentIndex + 1;
                targetPosition = pointToPatrol[currentIndex].position;
            }
        }
    }

    protected override IEnumerator FollowPlayer()
    {
        isPatrolling = false;
        StartCoroutine(base.FollowPlayer());
        yield return new WaitForSeconds(timeToStalker);
        StopAllCoroutines();
        isPatrolling = true;
    }
    
    
}
