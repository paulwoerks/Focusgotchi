using UnityEngine;

namespace Game.Data
{
    public class Initializer : MonoBehaviour
    {
        [SerializeField] MonstersDB monstersDB;
        [SerializeField] RaritiesDB raritiesDB;
        [SerializeField] GradientsDB gradientsDB;

        void Awake()
        {
            monstersDB.Initialize();
            raritiesDB.Initialize();
            gradientsDB.Initialize();
        }
    }
}
