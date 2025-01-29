using System;
using System.Collections.Generic;
using Game.Characters;
using Game.Data;
using Game.Management;
using Game.Management.Pooling;
using Game.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Levels.Main
{
    public class MonsterScreenUI : MonoBehaviour
    {
        [SerializeField] Color monsterLockedColor = Color.black;
        [SerializeField] TextMeshProUGUI nameText;
        [SerializeField] TextMeshProUGUI familyText;
        [SerializeField] MonsterStageUI stageUI;
        [SerializeField] RarityTextUI rarityUI;
        [SerializeField] EvolveButtonUI evolveButtonUI;
        [SerializeField] Transform monsterHolder;
        [SerializeField] GameObject socketUnlockedPrefab;
        [SerializeField] GameObject socketLockedPrefab;
        [SerializeField] Transform socketParent;

        [SerializeField] Button[] switchMonsterButtons;

        List<GameObject> sockets = new();
        private GameObject monsterModel;
#if UNITY_EDITOR
        [SerializeField] private GameObject mockupMonsters;
#endif
        private Monster activeMonster;

        MonsterPresetSO[] familyMembers;

        Vector3 defaultMonsterHolderRotation = new Vector3(0f, 45f, 0f);

        void OnEnable()
        {
            monsterHolder.rotation = Quaternion.Euler(defaultMonsterHolderRotation);
        }

        public void SetUI(string monsterName)
        {
            activeMonster = Singleton.Database.Monsters.GetMonster(monsterName);
            nameText.SetText(activeMonster.Name);
            familyText.SetText(activeMonster.Info.Family.Name);
            stageUI.SetStage(activeMonster.Info.Stage);
            rarityUI.SetRarity(activeMonster.Rarity.Name);
            SpawnModel();
            if (!activeMonster.IsUnlocked)
            {
                MonsterColorChanger colorChanger = monsterModel.GetComponent<MonsterColorChanger>();
                colorChanger.SetColor(monsterLockedColor);
                colorChanger.SetTexture(null);
            }
            monsterModel.GetComponent<Poser>().SetPosing(true);
            SpawnEvolutionSockets();
            evolveButtonUI.SetMonster(activeMonster);

            SetFamilyMemberButtons();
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

            familyMembers = activeMonster.Info.Family.Monsters;

            foreach (MonsterPresetSO monsterInfo in familyMembers)
            {
                Monster monster = Singleton.Database.Monsters.GetMonster(monsterInfo.Name);
                GameObject socket;

                if (monster.IsUnlocked)
                {
                    socket = Singleton.Pooler.Spawn(socketUnlockedPrefab, socketParent.position, socketParent.rotation, socketParent);
                    SelectionState state = monster.Equals(activeMonster) ? SelectionState.Selected : SelectionState.Unselected;
                    socket.GetComponent<IMonsterSettable>().SetMonster(monster);
                    socket.GetComponent<ISelectable>().SetState(state);
                }
                else
                {
                    socket = Singleton.Pooler.Spawn(socketLockedPrefab, socketParent.position, socketParent.rotation, socketParent);
                    socket.SetActive(true);
                    bool isActiveMonster = monsterInfo.Name == activeMonster.Name;
                    socket.GetComponent<MonsterEvolutionSocketLockedUI>().SetActive(isActiveMonster);
                }
                socket.GetComponent<IMonsterSettable>().SetMonster(monster);

                sockets.Add(socket);
                socket.transform.localScale = Vector3.one;
            }
        }

        void SetFamilyMemberButtons()
        {
            int stage = activeMonster.Info.Stage;

            bool hasPreviousMonster = stage > 0;
            switchMonsterButtons[0].interactable = hasPreviousMonster;

            bool hasNextMonster = stage < familyMembers.Length - 1;
            switchMonsterButtons[1].interactable = hasNextMonster;
        }

        public void SetPreviousMonter()
        {
            if (familyMembers == null) return;
            int previousStage = activeMonster.Info.Stage - 1;
            if (previousStage < 0) return;
            string previousName = familyMembers[previousStage].Name;
            SetUI(previousName);
        }

        public void SetNextMonter()
        {
            if (familyMembers == null) return;
            int nextStage = activeMonster.Info.Stage + 1;
            if (nextStage >= familyMembers.Length) return;
            string nextName = familyMembers[activeMonster.Info.Stage + 1].Name;
            SetUI(nextName);
        }

        public void EvolveMonster()
        {
            if (activeMonster.Count < 9) { throw new Exception("Count < 9"); }
            activeMonster.ReduceCount(9);
            string nextEvolution = familyMembers[activeMonster.Info.Stage + 1].Name;
            Singleton.Database.Monsters.AddMonsterCount(nextEvolution, 1);
            SpawnEvolutionSockets();
        }
    }
}
