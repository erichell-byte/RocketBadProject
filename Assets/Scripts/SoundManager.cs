using UnityEngine;

namespace DefaultNamespace
{
	public class SoundManager : MonoBehaviour
	{
		[SerializeField] private AudioSource audioSource;
		[SerializeField] private AudioClip rocketEngineSound;	
		[SerializeField] private float masterMusicVolume;
		
		private bool soundOff;

		
		public void PlayMusic(AudioClip clip, float volumeMultiplayer)
		{
			audioSource.volume = volumeMultiplayer * masterMusicVolume;
			audioSource.clip = clip;
			audioSource.Play();
		}

		public void PlayRocketLaunch()
		{
			if (soundOff || audioSource.isPlaying) return;
			audioSource.volume = masterMusicVolume;
			audioSource.clip = rocketEngineSound;
			audioSource.SetScheduledStartTime(1);
			audioSource.Play();
		}

		public void StopMusic()
		{
			audioSource.Stop();
		}

		public void SetSoundVolume(bool soundOff)
		{
			this.soundOff = soundOff;
			audioSource.volume = soundOff ? 0 : 1;
		}

		public void SwitchSoundMode()
		{
			SetSoundVolume(!soundOff);
		}

		public bool IsSoundOff()
		{
			return soundOff;
		}
	}
}