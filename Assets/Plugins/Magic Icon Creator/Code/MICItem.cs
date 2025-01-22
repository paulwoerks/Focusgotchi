using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Specialized;
using System;



/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
/*
    MICItem, handles Item in UI and in World
*/
/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
namespace MagicIconCreator
{
    public class MICItem : MICItemData, IBeginDragHandler, IDragHandler, IEndDragHandler
    {

        [HideInInspector]
        public Slot currentSlot = null;     // last Inventory slot the item was in
        [HideInInspector]
        public bool dropHandled = false;    // only used by MovementAnimation

        Inventory pickupInventory;
        Transform startParent;
        Vector2 offset;
        public static MICItem itemBeingDragged;

        void Awake()
        {
            GameObject go = GameObject.Find("Inventory");
            if (go)
            {
                pickupInventory = go.GetComponentInChildren<Inventory>();
            }

        }


        ///------------------------------- drag&drop-interfaces----------------------------//
        public void OnBeginDrag(PointerEventData eventData)
        {
            // only happens in UI
            itemBeingDragged = this;
            dropHandled = false;
            startParent = transform.parent;
            GetComponent<CanvasGroup>().blocksRaycasts = false;
            offset = ((Vector2)transform.position) - eventData.position;

            // this is to make sure to render the draggedItem at last:
            transform.SetParent(GetComponentInParent<Canvas>().transform);
        }

        public void OnDrag(PointerEventData eventData)
        {
            transform.position = eventData.position + offset;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            // This is called after OnDrop()
            itemBeingDragged = null;

            if (!dropHandled)
            {
                GetComponent<CanvasGroup>().blocksRaycasts = true; //
                if (transform.parent == GetComponentInParent<Canvas>().transform)
                {
                    // dropped nowhere, else GO would have a new parent (set in OnDrop of new parent), so restore the parent
                    transform.SetParent(startParent);
                }
            }

        }
        ///------------------------------- /drag&drop-interfaces----------------------------//


        public void ThrowToWorld()
        {
            // called if Item is in UI:
            // creates the world Prefab and releases it into the world.
            // deletes itself if it was successful

            if (itemPrefabInWorld == null) return;

            GameObject itemInWorld = (GameObject)Instantiate(itemPrefabInWorld);
            Bounds meshBounds = Extensions.CalcEnclosingBounds(itemInWorld);

            Ray ray = Camera.main.ScreenPointToRay(InputHandler.GetMousePos());
            float heightFactor = InputHandler.GetMousePos().y / Screen.height; // 0 for bottom, 1 for top
            itemInWorld.transform.position = ray.GetPoint(Mathf.Max( meshBounds.extents.magnitude*1.5f, 1.3f));


            Rigidbody[] rb = itemInWorld.GetComponentsInChildren<Rigidbody>();
            for (int i=0; i< rb.Length; i++)
            {
                // apply a velocity
                Vector3 vel = ray.direction * (1f + heightFactor * 4f);
                rb[i].velocity = vel;
            }

            if (pickupInventory)   pickupInventory.AddCount(-1); // only for tracking
            Destroy(gameObject);
        }


        bool ToUI(MICItem  item)
        {
            if (item == null) return false;
            if (item.itemPrefabInUI == null) return false;

            GameObject go = Instantiate(item.itemPrefabInUI);
            MICItem worldtem = go.GetComponent<MICItem>();
            pickupInventory.AddItem(worldtem);

            Destroy(item.gameObject); //
            return true;
        }

        void ToUI()
        {
            // called if Item is in World:
            // creates the UI Prefab and adds it to pickup inventory
            // CreateItems will add MICItem.cs and set itemPrefabInUI to null or anything valid depending on AddPhysicsSettings. This is:
            // MICItem.cs only present on root on AddPhysicsSettings.DoNotTouch || AddPhysicsSettings.WeAreAsOne, else on root and every child mesh
            // MICItem.itemPrefabInUI==null on all childs on AddPhysicsSettings.SplitMeshesOnly, valid on root
            // MICItem.itemPrefabInUI==null or valid on all childs on AddPhysicsSettings.TrySplitMeshesAndUI, valid on root
            // this information is used here to find the correct prefab to create and to destroy the correct game object

            if (!ToUI(this))
            {
                ToUI(transform.root.gameObject.GetComponent<MICItem>());
            }
            else
            {
                if (gameObject != transform.root.gameObject && transform.root.childCount == 1 && transform.root.GetComponent<MeshFilter>() ==null)
                {
                    // I'm the last child GO and will be deleted at the end of the frame, so delete the empty useless parent
                    Destroy(transform.root.gameObject);
                }
            }

        }

        void OnMouseDown()
        {
            // called from unity if mesh is present on click in world
            if (pickupInventory == null) return; // nowhere to stick it
            ToUI();
        }


    }
}