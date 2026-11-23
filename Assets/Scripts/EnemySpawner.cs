using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject _enemyPrefab;   // prefab del enemigo (desde la carpeta Project)
    [SerializeField] Transform _spawnPoint;     // opcional: si está vacío usa la posición del portal
    [SerializeField] float _spawnRate = 5f;     // segundos entre enemigos
    [SerializeField] int _maxEnemies = 0;       // 0 = sin límite

    int _spawned;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (_maxEnemies == 0 || _spawned < _maxEnemies)
        {
            yield return new WaitForSeconds(_spawnRate);
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        Transform point = _spawnPoint ? _spawnPoint : transform;
        Instantiate(_enemyPrefab, point.position, point.rotation);
        _spawned++;
    }
}