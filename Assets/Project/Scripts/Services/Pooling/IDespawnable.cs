namespace Game.Services.Pooling
{
    ///<summary>
    ///Pooled Objects can use this interface to call something when spawning
    ///</summary>///
    public interface IDespawnable
    {
        void OnDespawn() { }
    }
}