using UnityEngine;
using System.Collections.Generic;
using Game.Data;
using Game.Characters;
using System.Collections;
using Game.Events;
using Game.Services.Pooling;
using Game.Pathfinding;
using Sirenix.OdinInspector;

namespace Game.Levels.Main
{
    public class MonsterSpawner : MonoBehaviour
    {
        [SerializeField] bool debug;
        [Header("Settings")]
        [SerializeField] Vector2Int gridSize = new Vector2Int(20, 20);
        [SerializeField] float cellSize = 1f;
        [SerializeField] float spawnHeight = 4.5f;
        [SerializeField] Vector2 idleTime = new Vector2(3, 8);
        [Header("References")]
        [SerializeField] PoolerSO pooler;
        [SerializeField] PresetsDB presetsDB;
        [SerializeField] Transform monsterHolder;
        [SerializeField] GameObject spawnFX;
        [Header("Listening to ...")]
        [SerializeField] VoidEventSO OnMonstersUpdated;
        List<GameObject> monstersSpawned = new();
        Pathfinder pathfinder;

        void Awake()
        {
            pathfinder = new(gridSize, cellSize, Vector3.zero, debug);
        }

        void OnEnable()
        {
            OnMonstersUpdated.Subscribe(SpawnMonsters, this);
        }

        void OnDisable()
        {
            OnMonstersUpdated.Unsubscribe(SpawnMonsters, this);
        }

        [Button("Spawn Monsters")]
        void SpawnMonsters()
        {
            if (debug) Debug.Log("Spawning monsters ...");
            if (monstersSpawned.Count > 0) ResetMonsters();

            foreach (MonsterFamilySO family in presetsDB.Monsters.Families)
            {
                Monster highestMonsterOfFamily = presetsDB.Monsters.GetHighestMonsterUnlocked(family);
                if (highestMonsterOfFamily == null) continue;
                StartCoroutine(SpawnMonster(highestMonsterOfFamily.Prefab, GetRandomSpawnPosition(), GetRandomRotation(), monsterHolder));
            }
            if (debug) Debug.Log($"{monstersSpawned.Count} monsters spawned");
        }

        void ResetMonsters()
        {
            StopAllCoroutines();
            foreach (GameObject monster in monstersSpawned)
            {
                if (monster != null) pooler.Despawn(monster);
            }
            monstersSpawned.Clear();
        }

        IEnumerator SpawnMonster(GameObject prefab, Vector3 position, Quaternion rotation, Transform parent)
        {
            while (!pooler.HasPooler)
            {
                yield return 0;
            }
            float spawnDelay = 0.7f;
            pooler.Spawn(spawnFX, position, rotation, monsterHolder);

            yield return new WaitForSeconds(spawnDelay);

            GameObject monster = pooler.Spawn(prefab, position, rotation, parent);
            monstersSpawned.Add(monster);
            Patroller patroller = monster.GetComponent<Patroller>();
            patroller.SetPathfinder(pathfinder);
            patroller.SetIdleTime(idleTime);
            patroller.SetPatrolling();
        }

        Vector3 GetRandomSpawnPosition()
        {
            bool isWalkable = false;
            Vector3 spawnPosition = Vector3.zero;
            Vector3 spawnBoundaries = new Vector3(gridSize.x / 2f * cellSize, spawnHeight, gridSize.y / 2f * cellSize);
            while (!isWalkable)
            {
                spawnPosition = new Vector3(Random.Range(-spawnBoundaries.x, spawnBoundaries.x), spawnHeight, Random.Range(-spawnBoundaries.z, spawnBoundaries.z));
                isWalkable = pathfinder.GetNode(spawnPosition).isWalkable;
            }
            return spawnPosition;
        }
        Quaternion GetRandomRotation() => Quaternion.Euler(0, Random.Range(0, 360), 0);
    }
}
