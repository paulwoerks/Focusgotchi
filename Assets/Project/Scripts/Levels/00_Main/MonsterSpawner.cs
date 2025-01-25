using UnityEngine;
using System.Collections.Generic;
using Game.Management;
using Game.Data;
using Game.Characters;
using System.Collections;

namespace Game.Levels.Main
{
    public class MonsterSpawner : MonoBehaviour
    {
        [SerializeField] Vector2 mapSize = new Vector2(20, 10);
        [SerializeField] float spawnHeight = 4.5f;
        [SerializeField] List<GameObject> activeInstances;
        [SerializeField] MonsterCollectionSO monsterCollection;

        [SerializeField] Transform monsterHolder;
        [SerializeField] GameObject spawnFX;

        private void Awake()
        {
            SpawnMonsters();
        }

        void OnEnable()
        {
            monsterCollection.OnReset.AddListener(Reset);
        }

        void OnDisable()
        {
            StopAllCoroutines();
            Reset();
            monsterCollection.OnReset.RemoveListener(Reset);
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
            foreach (Monster monster in monsterCollection.GetAll())
            {
                StartCoroutine(Spawn(monster.Info));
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

        IEnumerator Spawn(MonsterPresetSO type)
        {
            float spawnDelay = 0.7f;
            Vector3 position = GetRandomPosition();
            Quaternion rotation = GetRandomRotation();
            Singleton.Pooler.Spawn(spawnFX, position, rotation);

            yield return new WaitForSeconds(spawnDelay);

            GameObject monster = Singleton.Pooler.Spawn(type.Visual, position, rotation, monsterHolder);
            activeInstances.Add(monster);
            monster.GetComponent<Patroller>().SetPatrolling(true);
        }
    }
}
