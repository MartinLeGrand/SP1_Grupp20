using UnityEngine;

public static class IPlayRandomAudioClip
{
    // Helper function to get random audio clip from an array
    public static void PlayRandomAudioClipOneShot(AudioClip[] clips,AudioSource audioSource , float volume, float minPitch, float maxPitch)
    {
        if (clips == null || clips.Length == 0)
            return;
            
        audioSource.pitch = Random.Range(minPitch, maxPitch);

        audioSource.volume = volume;

        audioSource.PlayOneShot(clips[Random.Range(0, clips.Length)], Mathf.Clamp01(volume));
    }
    public static void PlayRandomAudioClip(AudioClip[] clips,AudioSource audioSource , float volume, float minPitch, float maxPitch)
    {
        if (clips == null || clips.Length == 0)
            return;
            
        audioSource.pitch = Random.Range(minPitch, maxPitch);

        audioSource.clip = clips[Random.Range(0, clips.Length)];
        
        audioSource.volume = volume;
        
        audioSource.Play();
    }
}


