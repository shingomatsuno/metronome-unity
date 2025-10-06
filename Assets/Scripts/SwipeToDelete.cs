using UnityEngine;
using UnityEngine.EventSystems;

namespace Metronome.Scripts
{
    public class SwipeToDelete : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private Vector3 startPos;
        private RectTransform rectTransform;
        private ListManager listManager;
        private int originalIndex;
        private float threshold = 450f; // スワイプ閾値

        void Awake() => rectTransform = GetComponent<RectTransform>();

        public void OnBeginDrag(PointerEventData eventData)
        {
            startPos = rectTransform.anchoredPosition;
            listManager = GameObject.Find("ListPanel").GetComponent<ListManager>();
            originalIndex = transform.GetSiblingIndex();
        }

        public void OnDrag(PointerEventData eventData)
        {
            rectTransform.anchoredPosition += new Vector2(eventData.delta.x, 0);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            var distans = -(rectTransform.anchoredPosition.x - startPos.x);
            if (distans > threshold)
            {
                var tempoList = listManager.tempoList;
                tempoList.list.RemoveAt(originalIndex);
                listManager.CreateList(tempoList);
                listManager.SaveList(tempoList);
            }
            else
            {
                // 元の位置に戻す
                rectTransform.anchoredPosition = startPos;
            }
        }
    }
}
