using UnityEngine;

public class HealthBar : MonoBehaviour
{
    public RectTransform fill; //  health bar visually fill upp
    public void SetHealth(int current, int max) // uodate health bar using players current and max health
    {
        float ratio = Mathf.Clamp01((float)current/max); // calcukate % of health remaining and keep value bw 0 and 1
        fill.localScale = new Vector3(ratio, 1f, 1f); // change width of health bar acc to health percentage
    }
}