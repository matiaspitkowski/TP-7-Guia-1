using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DatosDelUsuario : MonoBehaviour
{

    public string nombre = "Matias";
    public int edad = 16;
    public float estatura = 1.69f;
    public bool DonanteDeOrganos = true;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Mi nombre es "+ nombre + ", tengo " + edad + ", mido " + estatura + " metros y es " + DonanteDeOrganos + " que soy donante de organos.");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
