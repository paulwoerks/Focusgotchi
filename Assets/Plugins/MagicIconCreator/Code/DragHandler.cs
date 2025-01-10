using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.UI;



///////////////////////////////////////////////////////////////////////////////////////////////////////
/*
    Handler for every UI that can be dragged, Items, Inventories...
    Restriction: They must all share a common  canvas, meaning: be child of a Canvas

*/
///////////////////////////////////////////////////////////////////////////////////////////////////////

namespace MagicIconCreator
{

    public class DragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public bool snapOnStartDrag = true;
        public static GameObject GOBeingDragged;
        [System.NonSerialized]
        public bool dropHandled = false; // set this to true in Drop() if you don't want the DragHandler to interfere


        Transform startParent;
        Vector2 offset;


        ///------------------------------- drag&drop-interfaces----------------------------//
        public void OnBeginDrag(PointerEventData eventData)
        {
            GOBeingDragged = gameObject;
            dropHandled = false;
            startParent = transform.parent;
            GetComponent<CanvasGroup>().blocksRaycasts = false;

            if (!snapOnStartDrag)
            {
                offset = ((Vector2)transform.position) - eventData.position;
            }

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

            GOBeingDragged = null;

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




    }
}