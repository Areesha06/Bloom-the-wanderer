using UnityEngine;
using UnityEngine.UI;

public class ButtonSounds : MonoBehaviour
{
    void Start()
    {
        foreach (Button b in GetComponentsInChildren<Button>(true))
            b.onClick.AddListener(() => AudioManager.PlaySfx(Sfx.Click));
    }
}