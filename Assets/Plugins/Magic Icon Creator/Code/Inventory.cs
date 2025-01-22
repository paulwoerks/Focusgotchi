using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.UI;
using MagicIconCreator;


#if UNITY_EDITOR
using UnityEditor;
#endif


/////////////////////////////////////////////////////////////////////////////////////////////////////////
/*
    adds inventory- functionality to GO.. whatever is needed
*/
/////////////////////////////////////////////////////////////////////////////////////////////////////////


namespace MagicIconCreator
{

    public class Inventory : MonoBehaviour
    {

        public DropAndAddBehaviour.PresetDropBehaviour presetDropBehaviour;
        public DropAndAddBehaviour.PresetAddBehaviour presetAddBehaviour;
        public DropAndAddBehaviour.PresetAfterDropOrAddActions presetAfterDropOrAddActions;

        SolverSequence<DropAndAddBehaviour.Data> dropBehaviourSolverSequence;
        SolverSequence<DropAndAddBehaviour.Data> addBehaviourSolverSequence;
        SolverSequence<DropAndAddBehaviour.Data> afterDropOrAddActions;

        public GameObject slotPrefab; // prefab for a slot
        public int addSlotsOnGrow = 0;  // growing is off by default

        int curCount = 0;


        void Start()
        {
            dropBehaviourSolverSequence = DropAndAddBehaviour.me.GetDropSequence(presetDropBehaviour);
            addBehaviourSolverSequence = DropAndAddBehaviour.me.GetAddSequence(presetAddBehaviour);
            afterDropOrAddActions = DropAndAddBehaviour.me.GetAfterDropOrAddActions(presetAfterDropOrAddActions);

#if UNITY_EDITOR

            // load Items:
            string[] pathes = { "Assets/MagicIconCreator/Out/ItemsInUI" };
            string[] guids = AssetDatabase.FindAssets("t:prefab", pathes); // search path only
            int maxCount = guids.Length; // Math.Min(showMaxItems, guids.Length);

            curCount = 0;
            for (int i = 0; i < maxCount; i++)
            {
                string prefabPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                GameObject uiPrefab = (GameObject)AssetDatabase.LoadAssetAtPath(prefabPath, typeof(GameObject));
                if (uiPrefab == null) continue;

                GameObject curUIPrefab = (GameObject)Instantiate(uiPrefab);
                MICItem item = curUIPrefab.GetComponent<MICItem>();
                if (item)
                {
                    AddItem(item);
                }
            }

#endif
        }

        public void AddCount(int howMany = 1)
        {
            curCount += howMany;
            curCount = Math.Max(0, curCount);
            gameObject.FindChildDeep("Headline").GetComponent<Text>().text = "Inventory (" + curCount + ")";
        }

        public Slot Grow(int num = -1)
        {
            // return the first newly created Slot
            if (num < 0) num = addSlotsOnGrow;

            Slot first = null;
            Transform slots = gameObject.FindChildDeep("Slots").transform;


            if (slots && slotPrefab)
            {
                for (int i = 0; i < num; i++)
                {
                    GameObject go = (GameObject)Instantiate(slotPrefab);
                    go.name = "Slot";
                    go.GetComponent<Slot>().inventory = this;
                    go.transform.SetParent(slots.transform);
                    if (i == 0) first = go.GetComponent<Slot>();
                }
            }

            return first;
        }


        public void AddItem(MICItem item)
        {
            // not called from the drop-solver (yet?)
            if (item == null) return;

            DropAndAddBehaviour.Data data = new DropAndAddBehaviour.Data();
            data.slot = null;
            data.item = item;
            data.isDrop = false;
            data.targetInventory = this;

            addBehaviourSolverSequence.dbgInfoString = name + " (OnAdd)"; // enable debug
            //bool res = addBehaviourSolverSequence.StartSequence(data);
            addBehaviourSolverSequence.StartSequence(data);

            afterDropOrAddActions.dbgInfoString = name + " (OnAdd,Actions )"; // enable debug
            afterDropOrAddActions.StartSequence(data);

            AddCount(1);
            //return res;
        }



        public void OnDrop(Slot inSlot, MICItem item)
        {
            // called from a slot if MICItem is dropped onto it
            DropAndAddBehaviour.Data data = new DropAndAddBehaviour.Data();
            data.slot = inSlot;
            data.item = item;
            data.internalDrop = true;
            data.isDrop = true;
            data.targetInventory = this;

            dropBehaviourSolverSequence.dbgInfoString = name + " (OnDrop)"; // enable debug
            dropBehaviourSolverSequence.StartSequence(data);
            afterDropOrAddActions.dbgInfoString = name + " (OnDrop,Actions )"; // enable debug
            afterDropOrAddActions.StartSequence(data);
        }

    }

}

