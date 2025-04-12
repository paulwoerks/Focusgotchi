namespace Game.Services.FileIO
{
    [System.Serializable]
    public class MonsterData
    {
        public string Name;
        public int Count;
        public bool IsUnlocked;

        public MonsterData(string monsterName, int count, bool isUnlocked)
        {
            this.Name = monsterName;
            this.Count = count;
            this.IsUnlocked = isUnlocked;
        }
    }
}