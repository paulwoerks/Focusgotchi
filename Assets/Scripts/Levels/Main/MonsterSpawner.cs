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

        void Reset()
        {
            foreach (GameObject monster in activeInstances)
            {
                if (monster == null) continue;
                Singleton.Pooler?.Despawn(monster);
            }
            activeInstances.Clear();
        }

        void OnDisable()
        {
            StopAllCoroutines();
            Reset();
        }

        void SpawnMonsters()
        {
            foreach (MonsterGroup group in monsterDatabase.Collection)
            {
                MonsterInformationSO info = monsterDatabase.GetInfo(group.name);
                StartCoroutine(Spawn(info));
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

        IEnumerator Spawn(MonsterInformationSO info)
        {
            float spawnDelay = 0.7f;
            Vector3 position = GetRandomPosition();
            Quaternion rotation = GetRandomRotation();
            Singleton.Pooler.Spawn(spawnFX, position, rotation);

            yield return new WaitForSeconds(spawnDelay);

            GameObject newMonster = Singleton.Pooler.Spawn(info.Prefab, position, rotation);
            activeInstances.Add(newMonster);
            newMonster.GetComponent<MonsterController>().SetMode(MonsterMode.Patrolling);
        }
    }
}
