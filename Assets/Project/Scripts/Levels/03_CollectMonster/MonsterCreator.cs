using UnityEngine;
using Game.Management;
using Game.Data;
using Game.Characters;
using UnityEngine.Events;

namespace Game.Levels.CollectMonster
{
    public class MonsterCreator : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] EggSO egg;
        [SerializeField] Transform monsterVisualizer;

        [Header("Broadcasting on ...")]
        [SerializeField] StringEventSO OnMonsterNameSet;
        [SerializeField] StringEventSO OnMonsterRaritySet;

        [SerializeField] UnityEvent OnCreate;
        private void Start()
        {
            ChooseMonster();
            OnCreate.Invoke();
        }

        void ChooseMonster()
        {
            RaritySO rarity = egg.EggType.Rarity;
            int atStage = 0;
            Monster monster = Singleton.PresetsDB.Monsters.GerRandomMonsterAtRarity(rarity, atStage);

            if (monster == null)
            {
                Debug.LogWarning($"No monster of {egg.EggType.Rarity} found. Picking random");
                monster = Singleton.PresetsDB.Monsters.GetRandomMonster();
            }

            Spawn(monster);

            Camera.main.backgroundColor = monster.Rarity.Color;

            Singleton.PresetsDB.Monsters.AddMonsterCount(monster.UDID, egg.MonsterCount);
            if (debug) Debug.Log("Spawn Type: " + monster.Name);
        }

        void Spawn(Monster monster)
        {
            GameObject m = Singleton.Pooler.Spawn(monster.Prefab, monsterVisualizer.position, monsterVisualizer.rotation, monsterVisualizer);
            m.GetComponent<Poser>().SetPosing(true);
            OnMonsterNameSet?.Invoke(monster.Name);
            OnMonsterRaritySet?.Invoke(monster.Rarity.Name);
        }
    }
}