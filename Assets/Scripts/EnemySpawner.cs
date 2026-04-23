using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour {

    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform[] spawnPoints; // Arrastra aquí tus 2 (o más) objetos vacíos
    [SerializeField] float timeBetweenSpawns = 2.5f;

    void Start(){
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine(){
        while (true){
            SpawnAtRandomPoint();
            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }

    void SpawnAtRandomPoint(){
        if (spawnPoints.Length == 0) return;
        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform selectedPoint = spawnPoints[randomIndex];

        Instantiate(enemyPrefab, selectedPoint.position, Quaternion.identity,this.transform);
    }
}
