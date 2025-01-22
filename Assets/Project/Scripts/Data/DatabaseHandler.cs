using UnityEngine;

public class DatabaseHandler : MonoBehaviour
{
    [SerializeField] RarityDB rarityDB;
    [SerializeField] EggDB eggDB;
    [SerializeField] MonsterDB monsterDB;

    public RarityDB Rarities => rarityDB;
    public EggDB Eggs => eggDB;
    public MonsterDB Monsters => monsterDB;
}
