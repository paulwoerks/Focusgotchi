using Game.Management;
using Game.UI;
using UnityEngine;

namespace Game.Levels.Main
{
    public class MontersButtonUI : MonoBehaviour
    {
        [SerializeField] NotificationUI notificationUI;

        void OnEnable()
        {
            Singleton.Database.Monsters.OnEvolvableMonsterChanged += SetNotificationsActive;
        }

        void OnDisable()
        {
            Singleton.Database.Monsters.OnEvolvableMonsterChanged += SetNotificationsActive;
        }

        void SetNotificationsActive(bool hasEvolvableMonsters)
        {
            notificationUI.SetActive(hasEvolvableMonsters, Singleton.Database.Monsters.EvolvableMonsters.Count.ToString());
        }
    }
}
