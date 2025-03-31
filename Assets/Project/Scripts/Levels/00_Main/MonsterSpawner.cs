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
        [SerializeField] PresetsDB presetsDB;
        [SerializeField] Vector2 mapSize = new Vector2(20, 10);
        [SerializeField] float spawnHeight = 4.5f;
        [SerializeField] List<GameObject> activeInstances;

        [SerializeField] Transform monsterHolder;
        [SerializeField] GameObject spawnFX;

        private void Awake()
        {
            SpawnMonsters();
        }

        void OnEnable()
        {
            presetsDB.Monsters.OnReset.AddListener(Reset);
        }

        void OnDisable()
        {
            StopAllCoroutines();
            Reset();
            presetsDB.Monsters.OnReset.RemoveListener(Reset);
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
            List<Monster> monstersToSpawn = new();
            foreach (MonsterFamilySO family in presetsDB.Monsters.Families)
            {
                Monster highestMonsterOfFamily = presetsDB.Monsters.GetHighestMonsterUnlocked(family);
                if (highestMonsterOfFamily == null) continue;
                StartCoroutine(Spawn(highestMonsterOfFamily.Prefab));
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

        IEnumerator Spawn(GameObject prefab)
        {
            float spawnDelay = 0.7f;
            Vector3 position = GetRandomPosition();
            Quaternion rotation = GetRandomRotation();
            Singleton.Pooler.Spawn(spawnFX, position, rotation);

            yield return new WaitForSeconds(spawnDelay);

            GameObject monster = Singleton.Pooler.Spawn(prefab, position, rotation, monsterHolder);
            activeInstances.Add(monster);
            monster.GetComponent<Patroller>().SetPatrolling(true);
        }
    }
}
