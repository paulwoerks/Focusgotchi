using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using MagicIconCreator;



////////////////////////////////////////////////////////////////////////////////////////////////////////////////
/*
	DropToWorldArea, if item is dropped here, it will be deleted and it's world representation will be created.
*/
////////////////////////////////////////////////////////////////////////////////////////////////////////////////

namespace MagicIconCreator
{

    public class DropToWorldArea : MonoBehaviour, IDropHandler
    {
        public void OnDrop(PointerEventData eventData)
        {
            if (MICItem.itemBeingDragged != null)
            {
                MICItem.itemBeingDragged.ThrowToWorld();
            }
        }

    }
}
