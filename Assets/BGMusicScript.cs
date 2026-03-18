using System.Collections;
using System.Collections.Generic;
using UnityEngine;
 
public class BGMusicScript : MonoBehaviour
{
    public static BGMusicScript instance;
 
    void Awake()
    {
        if (instance != null)
            Destroy(gameObject);
        else
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
    }
}