using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private List<GameObject> listEnemy;
    [SerializeField] private GameObject player;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float minDistanceFromCamera = 5f;
    
    [SerializeField] private Collider2D worldEdge;
    
    [Range(0f, 10f)]
    [SerializeField] private float spawnDelay = 5f; 
  

    private void Start()
    {
        StartCoroutine(RandomSpawn());

        Messanger.onPlayerIsDead += () => StopAllCoroutines();
    }

    private IEnumerator RandomSpawn()
    {
        while (true)
        {
            int enemyVarianIndex = Random.Range(0, listEnemy.Count);
            Quaternion rotation = player.transform.rotation;
            rotation = rotation * Quaternion.Euler(0f, 180f, 0f);
            GameObject currentEnemy = Instantiate(listEnemy[enemyVarianIndex], GetRandomPointInWorldZone(), Quaternion.identity);
            currentEnemy.transform.GetChild(0).rotation = rotation;
            yield return new WaitForSeconds(spawnDelay);
        }
    }

    private Vector2 GetRandomPointInWorldZone() 
    {
        Bounds bounds = worldEdge.bounds;
        Vector2 result = Vector2.zero;
        while (true) 
        {
            result = new Vector2(Random.Range(bounds.min.x, bounds.max.x), Random.Range(bounds.min.y, bounds.max.y));
            if (Vector2.Distance(mainCamera.transform.position, result) >= minDistanceFromCamera)
                break;
        }
        
        return result;
    }
}
