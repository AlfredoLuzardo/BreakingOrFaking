using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundLibrary", menuName = "Breaking or Faking/Sound Library")]
public class SoundLibrary : ScriptableObject
{
    [Tooltip("One of these plays at random on each page turn.")]
    [SerializeField] private List<AudioClip> pageTurns = new List<AudioClip>();
    [SerializeField] private AudioClip bookOpen;
    [SerializeField] private AudioClip bookClose;
    [SerializeField] private AudioClip contradictionFound;
    [SerializeField] private AudioClip noContradiction;
    [SerializeField] private AudioClip buttonClick;

    public IReadOnlyList<AudioClip> PageTurns => pageTurns;
    public AudioClip BookOpen => bookOpen;
    public AudioClip BookClose => bookClose;
    public AudioClip ContradictionFound => contradictionFound;
    public AudioClip NoContradiction => noContradiction;
    public AudioClip ButtonClick => buttonClick;
}
