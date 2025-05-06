using UnityEngine;
using UnityEngine.Audio;

namespace Game.Services.Audio
{
    [CreateAssetMenu(fileName = "AudioChannel", menuName = "Audio/Audio Channel")]
    public class AudioChannelSO : ScriptableObject
    {
        [SerializeField] AudioMixerGroup mixerGroup;
        public AudioMixerGroup MixerGroup => mixerGroup;
        AudioPlayer audioPlayer;
        public void SetAudioPooler(AudioPlayer audioPlayer) => this.audioPlayer = audioPlayer;

        public void Play(PoolableAudio audio) => audioPlayer.Play(audio);
        public void Stop(PoolableAudio audio) => audioPlayer.Stop(audio);
    }
}
