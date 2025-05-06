using System;
using Game.Characters;
using Game.Data;
using Game.Services.Pooling;
using Game.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Levels.Main
{
    public class MonsterOverviewUI : MonoBehaviour
    {
        [SerializeField] Color monsterLockedColor = Color.black;
        [SerializeField] TextMeshProUGUI nameText;
        [SerializeField] RarityTextUI rarityUI;
        [SerializeField] MonsterStageIndicatorUI[] sockets;
        [SerializeField] EvolveButtonUI evolveButtonUI;
        [SerializeField] Transform monsterHolder;
        [SerializeField] Transform socketParent;
        [SerializeField] GameObject[] switchMonsterButtons;
        [Header("References")]
        [SerializeField] PoolerSO pooler;
        [SerializeField] PresetsDB presetsDB;
        private GameObject monsterModel;
#if UNITY_EDITOR
        [SerializeField] private GameObject mockupMonsters;
#endif
        private Monster activeMonster;
        MonsterPresetSO[] familyMembers;
        Vector3 defaultMonsterHolderRotation = new Vector3(0f, 45f, 0f);

        [SerializeField] UnityEvent OnMonsterEvolved;

        void OnEnable()
        {
            monsterHolder.rotation = Quaternion.Euler(defaultMonsterHolderRotation);
        }

        public void SetUI(string monsterName)
        {
            activeMonster = presetsDB.Monsters.GetMonster(monsterName);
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
            UpdateEvolutionSockets();
            evolveButtonUI.SetMonster(activeMonster);

            SetFamilyMemberButtons();
        }

        void SpawnModel()
        {
#if UNITY_EDITOR
            mockupMonsters.SetActive(false);
#endif
            if (monsterModel != null) pooler.Despawn(monsterModel);
            monsterModel = pooler.Spawn(activeMonster.Prefab, monsterHolder.position, monsterHolder.rotation, monsterHolder);
        }

        void UpdateEvolutionSockets()
        {
            familyMembers = activeMonster.Family.Monsters;

            for (int i = 0; i < 3; i++)
            {
                Monster monster = presetsDB.Monsters.GetMonster(familyMembers[i].Name);
                sockets[i].SetMonster(monster);
                bool isActiveMonster = monster.Name == activeMonster.Name;
                sockets[i].Select(isActiveMonster);
            }
        }

        void SetFamilyMemberButtons()
        {
            int stage = activeMonster.Stage;

            bool hasPreviousMonster = stage > 0;
            switchMonsterButtons[0].SetActive(hasPreviousMonster);

            bool hasNextMonster = stage < familyMembers.Length - 1;
            switchMonsterButtons[1].SetActive(hasNextMonster);
        }

        public void SetPreviousMonter()
        {
            if (familyMembers == null) return;
            int previousStage = activeMonster.Stage - 1;
            if (previousStage < 0) return;
            string previousName = familyMembers[previousStage].Name;
            SetUI(previousName);
        }

        public void SetMonster(int stage)
        {
            if (stage == activeMonster.Stage) return;
            string name = familyMembers[stage].Name;
            SetUI(name);
        }

        public void SetNextMonter()
        {
            if (familyMembers == null) return;

            int nextStage = activeMonster.Stage + 1;

            if (nextStage >= familyMembers.Length) return;

            string nextName = familyMembers[activeMonster.Stage + 1].Name;
            SetUI(nextName);
        }

        public void EvolveMonster()
        {
            if (activeMonster.Count < 9) { throw new Exception("Count < 9"); }
            activeMonster.ReduceCount(9);
            Monster nextStageMonster = presetsDB.Monsters.GetMonster(familyMembers[activeMonster.Stage + 1].Name);
            presetsDB.Monsters.AddMonsterCount(nextStageMonster.Name, 1);

            if (nextStageMonster.IsUnlocked)
            {
                UpdateEvolutionSockets();
                evolveButtonUI.UpdateUI();
            }
            else
            {
                SetUI(nextStageMonster.Name);
            }

            OnMonsterEvolved.Invoke();
        }
    }
}
