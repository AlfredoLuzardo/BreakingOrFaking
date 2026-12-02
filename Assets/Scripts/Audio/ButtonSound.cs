using UnityEngine;
using UnityEngine.UI;

// Plays the click sound when this button is pressed.
[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(SoundPlayer.PlayButtonClick);
    }
}
