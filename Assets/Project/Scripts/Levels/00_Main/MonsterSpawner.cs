using UnityEngine;
using System.Collections.Generic;
using Game.Data;
using Game.Characters;
using System.Collections;
using Game.Events;
using Game.Services.Pooling;

namespace Game.Levels.Main
{
    public class MonsterSpawner : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] PoolerSO pooler;
        [SerializeField] PresetsDB presetsDB;
        [SerializeField] Vector2 mapSize = new Vector2(20, 10);
        [SerializeField] float spawnHeight = 4.5f;
        [SerializeField] List<GameObject> monstersSpawned;

        [SerializeField] Transform monsterHolder;
        [SerializeField] GameObject spawnFX;
        [Header("Listening to ...")]
        [SerializeField] VoidEventSO OnMonstersUpdated;

        void OnEnable()
        {
            OnMonstersUpdated.Subscribe(SpawnMonsters, this);
        }

        void OnDisable()
        {
            OnMonstersUpdated.Unsubscribe(SpawnMonsters, this);
        }

        void SpawnMonsters()
        {
            if (debug) Debug.Log("Spawning monsters ...");
            if (monstersSpawned.Count > 0) Reset();

            foreach (MonsterFamilySO family in presetsDB.Monsters.Families)
            {
                Monster highestMonsterOfFamily = presetsDB.Monsters.GetHighestMonsterUnlocked(family);
                if (highestMonsterOfFamily == null) continue;
                StartCoroutine(Spawn(highestMonsterOfFamily.Prefab));
            }
        }

        void Reset()
        {
            StopAllCoroutines();
            foreach (GameObject monster in monstersSpawned)
            {
                if (monster != null) pooler.Despawn(monster);
            }
            monstersSpawned.Clear();
        }

        Vector3 GetRandomPosition()
        {
            Vector3 position = new Vector3(Random.Range(-mapSize.x, mapSize.x), 0, Random.Range(-mapSize.y, mapSize.y));
            position.y = spawnHeight;
            return position;
        }

        Quaternion GetRandomRotation()
        {
            return Quaternion.Euler(0, Random.Range(0, 360), 0);
        }

        IEnumerator Spawn(GameObject prefab)
        {
            while (!pooler.HasPooler)
            {
                yield return 0;
            }
            float spawnDelay = 0.7f;
            Vector3 position = GetRandomPosition();
            Quaternion rotation = GetRandomRotation();
            pooler.Spawn(spawnFX, position, rotation, monsterHolder);

            yield return new WaitForSeconds(spawnDelay);

            GameObject monster = pooler.Spawn(prefab, position, rotation, monsterHolder);
            monstersSpawned.Add(monster);
            monster.GetComponent<Patroller>().SetPatrolling(true);
        }
    }
}
