using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class keyboard_manager : MonoBehaviour
{
    public key[] keys;
    public int hola;
    void Start()
    {
        hola =  new Random.next(1, 33); 
       keys =GameObject.FindObjectsOfType<key>();
       Destroy (key[hola]);   
       }

    // Update is called once per frame
    void Update()
    {
        
    }
}
