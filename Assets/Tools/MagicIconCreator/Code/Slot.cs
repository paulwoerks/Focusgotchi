using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using System;
using MagicIconCreator;



namespace MagicIconCreator
{

    public class Slot : MonoBehaviour, IDropHandler
    {

        [System.NonSerialized]
        public Inventory inventory; // the parent Inventory


        public MICItem GetItem()
        {
            // can have only one MICItem
            if (transform.childCount > 0)
            {
                return transform.GetChild(0).gameObject.GetComponent<MICItem>();
            }
            return null;
        }

        public void AddItem(MICItem item)
        {
            item.transform.SetParent(transform, true);
            item.currentSlot = this;
        }


        public void OnDrop(PointerEventData eventData)
        {
            if (!MICItem.itemBeingDragged) return;
            inventory.OnDrop(this, MICItem.itemBeingDragged);
        }


        void Start()
        {
            inventory = GetComponentInParent<Inventory>();

            MICItem item = GetItem();
            if (item)
            {
                item.currentSlot = this; // in case MICItem comes from editor (is not added in game)
            }
        }




    }
}