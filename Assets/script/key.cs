using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class key : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    void OnMouseDown()    {
        Debug.Log("click en " + gameObject.name);
       transform.Translate (0,-1,0);
    }
    void OnMouseUp()    {
        Debug.Log("click en " + gameObject.name);
       transform.Translate (0,1,0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
