using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{

    public int ejemploInt = 10;
    public float ejemploFront = 20.3f; 
    public string ejemploString = "Hola";
    public bool aprobe = true;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log(ejemploInt);
        Debug.Log(ejemploFront);
        Debug.Log(ejemploString);
        Debug.Log(aprobe);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
