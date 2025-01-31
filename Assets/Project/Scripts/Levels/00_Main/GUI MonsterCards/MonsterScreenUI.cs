using System;
using System.Collections.Generic;
using Game.Characters;
using Game.Data;
using Game.Management;
using Game.UI;
using TMPro;
using UnityEngine;

namespace Game.Levels.Main
{
    public class MonsterScreenUI : MonoBehaviour
    {
        [SerializeField] Color monsterLockedColor = Color.black;
        [SerializeField] TextMeshProUGUI nameText;
        [SerializeField] RarityTextUI rarityUI;
        [SerializeField] MonsterStageIndicatorUI[] sockets;
        [SerializeField] EvolveButtonUI evolveButtonUI;
        [SerializeField] Transform monsterHolder;
        [SerializeField] Transform socketParent;

        [SerializeField] GameObject[] switchMonsterButtons;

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
            familyMembers = activeMonster.Info.Family.Monsters;

            for (int i = 0; i < 3; i++)
            {
                Monster monster = Singleton.Database.Monsters.GetMonster(familyMembers[i].Name);
                sockets[i].SetMonster(monster);
                if (monster == activeMonster)
                {
                    sockets[i].SetState(SelectionState.Selected);
                }
                else
                {
                    sockets[i].SetState(SelectionState.Unselected);
                }
            }
        }

        void SetFamilyMemberButtons()
        {
            int stage = activeMonster.Info.Stage;

            bool hasPreviousMonster = stage > 0;
            switchMonsterButtons[0].SetActive(hasPreviousMonster);

            bool hasNextMonster = stage < familyMembers.Length - 1;
            switchMonsterButtons[1].SetActive(hasNextMonster);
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
