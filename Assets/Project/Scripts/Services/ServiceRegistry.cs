
using Game.Services.FileIO;

namespace Game.Services
{
    public static class ServiceRegistry
    {

        public static SaveSystem FileIO => ServiceLocator.Instance.Get<SaveSystem>();

        public static void UnregisterAll()
        {
            ServiceLocator.Instance.Unregister<SaveSystem>();
        }
    }
}
