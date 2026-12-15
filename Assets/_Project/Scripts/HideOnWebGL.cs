using UnityEngine;


//ok so this is for the web version we put on itchio 

public class HideOnWebGL : MonoBehaviour
{
    void Awake() 
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer) //  check if game is running in web browser thru WebGL
            gameObject.SetActive(false); // hide and disables this obj if game is runing on webgl
    }
}