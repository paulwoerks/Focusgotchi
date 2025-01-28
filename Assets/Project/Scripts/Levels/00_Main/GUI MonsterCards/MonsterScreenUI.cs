using System.Collections.Generic;
using Game.Data;
using Game.Management;
using Game.UI;
using TMPro;
using UnityEngine;

namespace Game.Levels.Main
{
    public class MonsterScreenUI : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI nameText;
        [SerializeField] MonsterStageUI stageUI;
        [SerializeField] RarityTextUI rarityUI;
        [SerializeField] Transform monsterHolder;
        [SerializeField] GameObject socketUnlockedPrefab;
        [SerializeField] GameObject socketLockedPrefab;
        [SerializeField] Transform socketParent;

        List<GameObject> sockets = new();
        private GameObject monsterModel;
#if UNITY_EDITOR
        [SerializeField] private GameObject mockupMonsters;
#endif
        private Monster activeMonster;

        public void SetUI(string monsterName)
        {
            activeMonster = Singleton.Database.Monsters.GetMonster(monsterName);
            nameText.SetText(activeMonster.Name);
            stageUI.SetStage(activeMonster.Info.Stage);
            rarityUI.SetRarity(activeMonster.Rarity.Name);
            SpawnModel();
            SpawnEvolutionSockets();
        }

        void SpawnModel()
        {
#if UNITY_EDITOR
            mockupMonsters.SetActive(false);
#endif
            if (monsterModel != null) Singleton.Pooler.Despawn(monsterModel);
            monsterModel = Singleton.Pooler.Spawn(activeMonster.Prefab, monsterHolder.position, monsterHolder.rotation, monsterHolder);
        }

        void SpawnEvolutionSockets()
        {
            if (sockets.Count > 0)
            {
                Singleton.Pooler.Despawn(sockets);
                sockets.Clear();
            }
            foreach (Transform child in socketParent)
            {
                child.gameObject.SetActive(false);
            }

            MonsterPresetSO[] familyMembers = activeMonster.Info.Family.Monsters;

            foreach (MonsterPresetSO monsterInfo in familyMembers)
            {
                Monster monster = Singleton.Database.Monsters.GetMonster(monsterInfo.Name);
                GameObject socket;

                if (monster.IsUnlocked)
                {
                    socket = Singleton.Pooler.Spawn(socketUnlockedPrefab, socketParent.position, Quaternion.identity, socketParent);
                    SelectionState state = monster.Equals(activeMonster) ? SelectionState.Selected : SelectionState.Unselected;
                    socket.GetComponent<IMonsterSettable>().SetUI(monster);
                    socket.GetComponent<ISelectable>().SetState(state);
                }
                else
                {
                    socket = Singleton.Pooler.Spawn(socketLockedPrefab, socketParent.position, Quaternion.identity, socketParent);
                    socket.GetComponent<MonsterStageUI>().SetStage(monster.Info.Stage);
                    socket.SetActive(true);
                }


                sockets.Add(socket);
                socket.transform.localScale = Vector3.one;
            }
        }
    }
}
