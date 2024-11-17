using Game.Management;
using Game.Management.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.UI
{
    public class TimeSliderUI : MonoBehaviour, IBeginDragHandler, IEndDragHandler
    {
        [SerializeField] bool debug;
        [Header("Settings")]
        [SerializeField] float threshold_untouched = 250f;
        [SerializeField] float snapForce = 20f;

        [Header("Components")]
        [SerializeField] PoolableAudio sfx_timer_up;
        [SerializeField] PoolableAudio sfx_timer_down;
        [SerializeField] TimeSliderSectionUI[] sections;

        [Header("Broadcasting on ...")]
        [SerializeField] IntEventSO OnTimerSet;
        RectTransform sampleListItem;
        ScrollRect scrollRect;
        RectTransform contentPanel;
        HorizontalLayoutGroup horizontalLayoutGroup;

        int currentMinute;
        int currentIndex;
        float currentSnapSpeed;

        float snapThreshold;
        bool IsSnapping => scrollRect.velocity.magnitude <= snapThreshold;
        float ItemLength => sampleListItem.rect.width + horizontalLayoutGroup.spacing;

        void Awake()
        {
            scrollRect = GetComponent<ScrollRect>();
            contentPanel = scrollRect.content;
            horizontalLayoutGroup = contentPanel.GetComponent<HorizontalLayoutGroup>();
            sampleListItem = sections[0].GetComponent<RectTransform>();

            for (int i = 0; i < sections.Length; i++)
            {
                int time = (i + 1) * 5;
                sections[i].SetValue(time);
            }
        }

        void Update()
        {
            UpdateCenterItem();

            currentSnapSpeed = IsSnapping ? currentSnapSpeed + snapForce * Time.deltaTime : 0;
            if (IsSnapping) SnapToPosition();
        }

        public void OnBeginDrag(PointerEventData data)
        {
            if (debug) Debug.Log("[+]Drag");
            snapThreshold = 0f;
        }

        public void OnEndDrag(PointerEventData data)
        {
            if (debug) Debug.Log("[-]Drag");
            snapThreshold = threshold_untouched;
        }

        void SnapToPosition()
        {
            contentPanel.localPosition = new Vector3(
                Mathf.MoveTowards(contentPanel.localPosition.x, 0 - (currentIndex * ItemLength), currentSnapSpeed),
                contentPanel.localPosition.y,
                contentPanel.localPosition.z);
        }

        void UpdateCenterItem()
        {
            float currentPosition = 0 - contentPanel.localPosition.x;
            int nextIndex = Mathf.RoundToInt(currentPosition / ItemLength);
            nextIndex = Mathf.Clamp(nextIndex, 0, sections.Length - 1);

            int nextMinute = (int)Mathf.Floor(currentPosition / ItemLength);

            bool playSound = nextMinute != currentMinute;

            if (playSound)
            {

                PoolableAudio sound = nextMinute > currentMinute ? sfx_timer_up : sfx_timer_down;
                Singleton.Audio.Play(sound);
                currentMinute = nextMinute;

                if (debug) Debug.Log("Minute: " + nextMinute);
            }

            if (nextIndex.Equals(currentIndex)) return;

            currentIndex = nextIndex;
            OnTimerSet?.Invoke((currentIndex + 1) * 5);
        }
    }
}
