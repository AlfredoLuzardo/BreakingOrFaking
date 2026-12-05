using System.Collections.Generic;
using UnityEngine;

// Plays the shared sound effects for the current scene.
public class SoundPlayer : MonoBehaviour
{
    [Tooltip("Set this AudioSource's Output to your mixer's Master group so the volume setting applies.")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private SoundLibrary library;

    private static SoundPlayer instance;

    private static SoundLibrary Library => instance != null ? instance.library : null;

    private void Awake()
    {
        instance = this;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }

    public static void PlayButtonClick()
    {
        if (Library != null)
        {
            Play(Library.ButtonClick);
        }
    }

    public static void PlayPageTurn()
    {
        if (Library != null)
        {
            Play(PickRandom(Library.PageTurns));
        }
    }

    public static void PlayBookOpen()
    {
        if (Library != null)
        {
            Play(Library.BookOpen);
        }
    }

    public static void PlayBookClose()
    {
        if (Library != null)
        {
            Play(Library.BookClose);
        }
    }

    public static void PlayCheckResult(bool contradicts)
    {
        if (Library != null)
        {
            Play(contradicts ? Library.ContradictionFound : Library.NoContradiction);
        }
    }

    private static void Play(AudioClip clip)
    {
        if (clip != null && instance.audioSource != null)
        {
            instance.audioSource.PlayOneShot(clip);
        }
    }

    private static AudioClip PickRandom(IReadOnlyList<AudioClip> clips)
    {
        return clips.Count > 0 ? clips[Random.Range(0, clips.Count)] : null;
    }
}
