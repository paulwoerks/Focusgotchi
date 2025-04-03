using Game.Services.Pooling;
using Game.Services.Audio;
using Game.Services.SceneManagement;
using Game.Services.FileIO;

namespace Game.Services
{
    public static class ServiceRegistry
    {
        public static Pooler Pooler => ServiceLocator.Instance.Get<Pooler>();
        public static AudioPooler Audio => ServiceLocator.Instance.Get<AudioPooler>();
        public static SceneTransitionHandler Scenes => ServiceLocator.Instance.Get<SceneTransitionHandler>();

        public static SaveSystem FileIO => ServiceLocator.Instance.Get<SaveSystem>();
    }
}
