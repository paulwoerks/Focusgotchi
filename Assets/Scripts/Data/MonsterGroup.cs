namespace Game
{
    [System.Serializable]
    public class MonsterGroup
    {
        public string name;
        public int quantity;

        public MonsterGroup(string name, int quantity)
        {
            this.name = name;
            this.quantity = quantity;
        }
    }
}
