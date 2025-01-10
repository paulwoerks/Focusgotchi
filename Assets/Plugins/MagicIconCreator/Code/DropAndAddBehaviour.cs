using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine.UI;
using MagicIconCreator;



///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
/*
    encapsulates the Inventory Behaviour when in drop or add actions. Provides pre settings.
*/
///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////



namespace MagicIconCreator
{

    public class DropAndAddBehaviour : MonoBehaviour
    {
        public enum PresetDropBehaviour
        {
            Party = 0,
        }

        public enum PresetAddBehaviour
        {
            Party = 0,
        }

        public enum PresetAfterDropOrAddActions
        {
            none = 0,
        }

        public class Data
        {
            public Slot slot = null;
            public MICItem item = null;
            public bool internalDrop = false;
            public bool isDrop = false; // drop or add?
            public Inventory targetInventory = null;

        }


        public enum DropBehaviour
        {
            TryToAddToEmptySlotBelow,
            TryToExchangeIfInternal,
        }

        public enum AddBehaviour   //
        {
            TryToFindEmptySlotInInventory,
        }

        public enum AfterDropOrAddAction   //
        {
            None = 0,
        }


        public DropBehaviour[] customDropBehaviour;
        public AddBehaviour[] customAddBehaviour;
        public AfterDropOrAddAction[] customAfterDropOrAddAction;


        public static DropAndAddBehaviour me = null;    //use from other script: DropAndAddBehaviour.me.SomeVariableOrFunction
        DropBehaviour[][] dropPresets;
        AddBehaviour[][] addPresets;
        AfterDropOrAddAction[][] afterDropOrAddActionsPresets;

        List<MovementAnimation> moveAnims = new List<MovementAnimation>();


        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /*
            Get presets
        */
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public SolverSequence<Data> GetDropSequence(PresetDropBehaviour whichOne)
        {
            //
            return SolverSequence<Data>.AssembleFromEnumArray(this, dropPresets[(int)whichOne]);
        }

        public SolverSequence<Data> GetAddSequence(PresetAddBehaviour whichOne)
        {
            //
            return SolverSequence<Data>.AssembleFromEnumArray(this, addPresets[(int)whichOne]);
        }

        public SolverSequence<Data> GetAfterDropOrAddActions(PresetAfterDropOrAddActions whichOne)
        {
            //
            return SolverSequence<Data>.AssembleFromEnumArray(this, afterDropOrAddActionsPresets[(int)whichOne]);
        }


        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /*
            Unity
        */
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        void Awake()
        {
            if (me == null)
            {
                // is first instance ever created in game, save reference and set parent GO to not be destroyed when loading new level
                me = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (me != this)
            {
                // I'm a new instance of DropAndAddBehaviour hanging on a new GO, delete my parent GO and myself at the end of the frame:
                Destroy(gameObject);
            }

            if (me != this) return;

            Init();


        }


        // Update is called once per frame
        void Update()
        {
            UpdateMovementAnimations();

        }

        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /*
            Preset definitions
        */
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        void Init()
        {

            //--------------------- drop presets ---------------------//
            int dropPresetCount = Enum.GetNames(typeof(PresetDropBehaviour)).Length;

            dropPresets = new DropBehaviour[dropPresetCount][];
            dropPresets[(int)PresetDropBehaviour.Party] = new DropBehaviour[]
            {
            DropBehaviour.TryToAddToEmptySlotBelow,
            DropBehaviour.TryToExchangeIfInternal,
            };


            //--------------------- add presets ---------------------//
            int addPresetCount = Enum.GetNames(typeof(PresetAddBehaviour)).Length;

            addPresets = new AddBehaviour[addPresetCount][];

            addPresets[(int)PresetAddBehaviour.Party] = new AddBehaviour[]
            {
            AddBehaviour.TryToFindEmptySlotInInventory,
            };

            //--------------------- AfterDropOrAddActions  presets ---------------------//

            int afterCount = Enum.GetNames(typeof(PresetAfterDropOrAddActions)).Length;
            afterDropOrAddActionsPresets = new AfterDropOrAddAction[afterCount][];

            afterDropOrAddActionsPresets[(int)PresetAfterDropOrAddActions.none] = new AfterDropOrAddAction[]
            {
            AfterDropOrAddAction.None,
            };
        }// Init


        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /*
            AfterDropOrAddActions, they always have to return false because all actions should be executed,except of None which breaks the sequence
        */
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        bool None(Data data)
        {
            return true;
        }

        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /*
            try functions
        */
        /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


        bool TryToAddToEmptySlotBelow(Data data)
        {
            // works if empty slot is under dropped item and item matches slotFlags
            if (!data.slot) return false;
            if (data.slot.GetItem()) return false;

            data.slot.AddItem(data.item);
            if (data.isDrop) StartMoveBackAnimation(data.item);

            return true; //
        }

        bool TryToExchangeIfInternal(Data data)
        {
            if (!data.internalDrop) return false;
            return TryExchange(data);
        }



        bool TryExchange(Data data)
        {
            // works if item matches slotFlags and there is already an item in the slot
            if (!data.slot) return false;
            if (!data.slot.GetItem()) return false;
            if (!data.item.currentSlot) return false;

            Slot newItemOldSlot = data.item.currentSlot;
            MICItem oldItem = data.slot.GetItem();
            MICItem newItem = data.item;

            newItemOldSlot.AddItem(data.slot.GetItem());
            data.slot.AddItem(data.item);

            if (data.isDrop)
            {
                StartMoveBackAnimation(oldItem);
                StartMoveBackAnimation(newItem);
            }

            return true;
        }

        bool TryToFindEmptySlotInInventory(Data data)
        {
            // finds free slot and adds item, if there are no empty slots, it tries to create some and tries to add to the newly created ones

            // find first free matching slot:
            Slot[] mySlots = data.targetInventory.GetComponentsInChildren<Slot>();
            for (int i = 0; i < mySlots.Length; i++)
            {
                data.slot = mySlots[i];             //
                if (TryToAddToEmptySlotBelow(data))
                {
                    return true;
                }
            }

            // no free slots, look if you can add some
            if (data.targetInventory.addSlotsOnGrow > 0)
            {
                Slot firstFreeSlot = data.targetInventory.Grow();
                if (firstFreeSlot)
                {
                    data.slot = firstFreeSlot;
                    return TryToAddToEmptySlotBelow(data);
                }
            }

            return false;

        }

        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        /*
            movement animation.
        */
        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////


        void StartMoveBackAnimation(MICItem item, float animTimeFactor = 1.0f, bool useScrollRectAsParent = false)
        {
            MovementAnimation anim = new MovementAnimation();
            moveAnims.Add(anim);
            anim.StartMoveBackAnimation(item, animTimeFactor, useScrollRectAsParent);
        }

        void UpdateMovementAnimations()
        {
            if (moveAnims.Count == 0) return;

            for (int i = 0; i < moveAnims.Count; i++)
            {
                if (!moveAnims[i].UpdateAnimation())
                {
                    moveAnims[i] = null;
                }
            }

            moveAnims.RemoveAll(MICItem => MICItem == null); // remove all null
        }

        void RemoveMovementAnimations(int which)
        {
            moveAnims.RemoveAt(which);

        }




        class MovementAnimation
        {
            // animates an item back, it is assumed that the item has the parent set to which it wants to animate back
            float animTime;  // time to animate position back

            public MICItem item;
            Vector3 startPosition;
            Vector3 endPosition;
            Transform itemParent;
            float curAnimTime;
            float animTimeFactor;
            bool useScrollRectAsParent;

            CmdSequence cmdSeq;

            public void StartMoveBackAnimation(MICItem theItem, float theAnimTimeFactor, bool theUseScrollRectAsParent)
            {
                item = theItem;
                animTimeFactor = theAnimTimeFactor;
                useScrollRectAsParent = theUseScrollRectAsParent;

                // create CmdSequence:
                cmdSeq = new CmdSequence();

                cmdSeq.AddFunction(Init);
                cmdSeq.AddAFrameToWait();

                cmdSeq.AddFunction(Tick);
                cmdSeq.AddFunction(CleanUp);

                cmdSeq.StartSequence();
            }

            public bool UpdateAnimation()
            {
                return cmdSeq.UpdateSequence();
            }


            bool Init()
            {
                item.dropHandled = true; // tell item to not set parents or any other stuff in it's OnEndDrag()

                itemParent = item.transform.parent;
                startPosition = item.transform.position;
                endPosition = item.transform.parent.position;

                float minAnimTime = 0.1f;
                float maxAnimTime = 0.6f;

                float l = (startPosition - endPosition).magnitude;
                animTime = 0.1f + (l / 1920.0f) * maxAnimTime;
                animTime *= animTimeFactor;
                animTime = Mathf.Clamp(animTime, minAnimTime, maxAnimTime);

                // animating on Inventory with ScrollRect (and therefore Mask) will animate all Items in case of Insert. Because MICItem is normally parented
                // to Canvas, there is no clipping (ScrollRect->Mask) anymore. Assure clipping in this case by parenting MICItem to ScrollRect.
                Transform parent = null;
                if (useScrollRectAsParent)
                {
                    ScrollRect scrollRect = item.GetComponentInParent<Inventory>().GetComponentInChildren<ScrollRect>();
                    if (scrollRect) parent = scrollRect.transform;
                }
                if (!parent) parent = item.GetComponentInParent<Canvas>().transform;


                item.transform.SetParent(parent); //
                item.GetComponent<CanvasGroup>().blocksRaycasts = false;
                curAnimTime = 0;

                return false;
            }

            bool Tick()
            {
                curAnimTime += Time.deltaTime;
                float t = curAnimTime / animTime;

                endPosition = itemParent.position;

                Vector3 newPos = Vector3.Lerp(startPosition, endPosition, t);
                item.transform.position = newPos;

                return (t < 1.0f);
            }

            bool CleanUp()
            {
                item.transform.position = endPosition;
                item.transform.SetParent(itemParent);
                item.GetComponent<CanvasGroup>().blocksRaycasts = true;
                return false; // finished
            }



        }// MovementAnimation




    }
}