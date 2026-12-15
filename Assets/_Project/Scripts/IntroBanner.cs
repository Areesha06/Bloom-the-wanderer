using System.Collections;
using UnityEngine;

public class IntroBanner : MonoBehaviour
{
    [Header("Display Timing")] // heading in inspectorr
    public float displayDuration =3.5f; // how many seconds intro bajnner should remain visible

    void Start()
    {StartCoroutine(ShowAndHideBanner());} // startt coroutine when game begin

    IEnumerator ShowAndHideBanner() // a coroutine that controls when bannmer appear and disappear
    {
        gameObject.SetActive(true); // make banner visibe and activee
        yield return new WaitForSeconds(displayDuration); // wait for specified number of secs
        gameObject.SetActive(false); // hide and disable bannmer after waiting timee
    }
}