using UnityEngine;
using System.Collections.Generic;
using Game.Management;
using System.Collections;

namespace Game
{
    public class MonsterSpawner : MonoBehaviour
    {
        [SerializeField] Vector2 mapSize = new Vector2(20, 10);
        [SerializeField] float spawnHeight = 4.5f;
        [SerializeField] MonsterDatabaseSO monsterDatabase;
        [SerializeField] List<GameObject> activeInstances;

        [SerializeField] GameObject spawnFX;

        private void Awake()
        {
            SpawnMonsters();
        }

        void OnEnable()
        {
            monsterDatabase.OnReset.AddListener(Reset);
        }

        void OnDisable()
        {
            StopAllCoroutines();
            Reset();
            monsterDatabase.OnReset.RemoveListener(Reset);
        }

        void Reset()
        {
            foreach (GameObject monster in activeInstances)
            {
                if (monster != null) Singleton.Pooler?.Despawn(monster);
            }
            activeInstances.Clear();
        }

        void SpawnMonsters()
        {
            foreach (MonsterGroup group in monsterDatabase.Collection)
            {
                MonsterSO monster = monsterDatabase.GetMonster(group.Name);
                StartCoroutine(Spawn(monster));
            }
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

        IEnumerator Spawn(MonsterSO monster)
        {
            float spawnDelay = 0.7f;
            Vector3 position = GetRandomPosition();
            Quaternion rotation = GetRandomRotation();
            Singleton.Pooler.Spawn(spawnFX, position, rotation);

            yield return new WaitForSeconds(spawnDelay);

            GameObject newMonster = Singleton.Pooler.Spawn(monster.Visual, position, rotation);
            activeInstances.Add(newMonster);
            newMonster.GetComponent<Patroller>().SetPatrolling(true);
        }
    }
}
