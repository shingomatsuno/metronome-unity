using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;

namespace Metronome.Scripts
{
    public class DragToSort : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private Transform parent;
        private ListManager listManager;
        private int originalIndex;

        public void OnBeginDrag(PointerEventData eventData)
        {
            listManager = GameObject.Find("ListPanel").GetComponent<ListManager>();
            parent = transform.parent;
            originalIndex = transform.GetSiblingIndex();
            transform.SetAsLastSibling(); // ドラッグ中は一番上に
        }

        public void OnDrag(PointerEventData eventData)
        {
            transform.position = eventData.position;

            for (int i = 0; i < parent.childCount; i++)
            {
                if (parent.GetChild(i) == transform) continue;
                if (transform.position.y > parent.GetChild(i).position.y)
                {
                    transform.SetSiblingIndex(i);
                    break;
                }
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            int newIndex = transform.GetSiblingIndex();
            var tempoList = listManager.tempoList;
            var origin = tempoList.list[originalIndex];
            tempoList.list.RemoveAt(originalIndex);
            tempoList.list.Insert(newIndex, origin);
            listManager.CreateList(tempoList);
            listManager.SaveList(tempoList);
        }
    }
}
