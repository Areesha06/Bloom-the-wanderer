using UnityEngine;
using UnityEngine.UI;// so we can use UI elements like button

public class ButtonSounds : MonoBehaviour
{
    void Start()
    {foreach (Button b in GetComponentsInChildren<Button>(true)) // ok so this find all button components attached to GameObject and its child objects.
        // true mean it also find buttons that are currently not activee
        b.onClick.AddListener(() => AudioManager.PlaySfx(Sfx.Click));  // add function that play click sound whenever button is clickd
    }
}