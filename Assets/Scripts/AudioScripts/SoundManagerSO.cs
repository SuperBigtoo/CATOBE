using Assets.Scripts.Services;
using UnityEngine;

namespace Assets.Scripts.AudioScripts
{
    [CreateAssetMenu(fileName = "SoundManager", menuName = "Scriptable Objects/Audio/Sound Manager")]
    public class SoundManagerSO : ScriptableObject
    {
        private static SoundManagerSO _instance;

        public static SoundManagerSO Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = UtilsClass.LoadResource<SoundManagerSO>("Audio/SoundManager");
                }
                return _instance;
            }
        }

        public AudioSource soundObject;

        private static float _volumeChangeMultiplier = 0.15f;
        private static float _pitchChangeMultiplier = 0.1f;

        public static void PlaySoundFXClip(AudioClip audioClip, Vector3 soundPos, float volume = 1f)
        {
            float randomVolume = Random.Range(volume - _volumeChangeMultiplier, volume + _volumeChangeMultiplier);
            float randomPitch = Random.Range(1f - _pitchChangeMultiplier, 1f + _pitchChangeMultiplier);

            AudioSource audio = Instantiate(Instance.soundObject, soundPos, Quaternion.identity);

            audio.clip = audioClip;
            audio.volume = randomVolume;
            audio.pitch = randomPitch;
            audio.Play();
        }

        public static void PlaySoundFXClip(AudioClip[] audioClip, Vector3 soundPos, float volume = 1f)
        {
            int randomIndex = Random.Range(0, audioClip.Length);
            float randomVolume = Random.Range(volume - _volumeChangeMultiplier, volume + _volumeChangeMultiplier);
            float randomPitch = Random.Range(1f - _pitchChangeMultiplier, 1f + _pitchChangeMultiplier);

            AudioSource audio = Instantiate(Instance.soundObject, soundPos, Quaternion.identity);

            audio.clip = audioClip[randomIndex];
            audio.volume = randomVolume;
            audio.pitch = randomPitch;
            audio.Play();
        }
    }
}
