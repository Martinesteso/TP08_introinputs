using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pincheScript : MonoBehaviour
{

    public float rotartionSpeed;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space)){
             rotartionSpeed = 2f;
        }
        if(Input.GetKeyUp(KeyCode.Space)){
            rotartionSpeed = 0f;
        }

       
        transform.Rotate(0,rotartionSpeed,0);
    }
}
