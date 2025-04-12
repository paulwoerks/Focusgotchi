using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Game.Services;
using Game.Services.Audio;
using Game.Events;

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
        [SerializeField] IntEventSO OnSetStartTime;
        [SerializeField] UnityEvent OnDragStart;
        [SerializeField] UnityEvent OnDragEnd;
        [SerializeField] UnityEvent OnSelectionChanged;

        RectTransform sampleListItem;
        ScrollRect scrollRect;
        RectTransform contentPanel;
        HorizontalLayoutGroup horizontalLayoutGroup;

        float currentPitch = 0.8f;

        int currentMinute;
        int currentIndex = -1;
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
            OnDragStart?.Invoke();
        }

        public void OnEndDrag(PointerEventData data)
        {
            if (debug) Debug.Log("[-]Drag");
            snapThreshold = threshold_untouched;
            OnDragEnd?.Invoke();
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
            int lastIndex = currentIndex;
            float currentPosition = 0 - contentPanel.localPosition.x;
            currentIndex = Mathf.RoundToInt(currentPosition / ItemLength);
            currentIndex = Mathf.Clamp(currentIndex, 0, sections.Length - 1);

            if (currentIndex.Equals(lastIndex)) return;

            OnSelectionChanged?.Invoke();

            int nextMinute = (int)Mathf.Floor(currentPosition / ItemLength);

            bool playSound = nextMinute != currentMinute;

            if (playSound)
            {
                PoolableAudio sound = Random.Range(0, 2) == 1 ? sfx_timer_up : sfx_timer_down;
                float pitchMod = nextMinute > currentMinute ? 0.05f : -0.05f;
                currentPitch += pitchMod;
                sound.SetPitch(currentPitch);
                ServiceRegistry.Audio.Play(sound);
                currentMinute = nextMinute;

                if (debug) Debug.Log("Minute: " + nextMinute);
            }
            int minutes = (currentIndex + 1) * 5;

            if (debug) Debug.Log("Set " + minutes);
            OnSetStartTime?.Invoke(minutes);
        }
    }
}
