using UnityEngine;

public static class AudioHelper
{
    public static AudioSource PlayClip2D(AudioClip clip, float volume, bool loop = false)
    {
        GameObject audioObject = new GameObject("2DAudio");
        AudioSource audioSource = audioObject.AddComponent<AudioSource>();
        audioSource.clip = clip;
        audioSource.volume = volume;
        audioSource.spatialBlend = 0f;
        audioSource.loop = loop;
        audioSource.Play();
        if (!loop)
        {
            Object.Destroy(audioObject, clip.length);
        }
        return audioSource;
    }
}