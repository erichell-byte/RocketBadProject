using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BadThingsDetectorComponent : MonoBehaviour
{
    public Action OnCollect;
    public Action OnEnemyTouched;
    public Action OnBadWallTouched;
    public Action OnFinishTouched;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BadWall"))
        {
            OnBadWallTouched?.Invoke();
        }
        else if (other.CompareTag("Finish"))
        {
            OnFinishTouched?.Invoke();
        }
        else if (other.CompareTag("Collectables"))
        {
            OnCollect?.Invoke();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Enemy"))
        {
            OnEnemyTouched?.Invoke();
        }
    }
}
