using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RestadorUnitario : MonoBehaviour
{
    public TMP_InputField intputNum;
     float numRestado = 0F;
     float numRestado2 = 0F;
    public TextMeshProUGUI resultadoResta;
    public int cantidadDeClicks ;
    
    // Start is called before the first frame update
    void Start()
    {
        resultadoResta.gameObject.SetActive(false);
    }
    
    
    public void RestarUno()
{
    cantidadDeClicks = cantidadDeClicks + 1;
    numRestado = float.Parse(intputNum.text) - cantidadDeClicks;
    numRestado2 = numRestado;   
    resultadoResta.gameObject.SetActive(true);
    if(0<numRestado2){ 
        resultadoResta.text = "El resultado de la resta es: " + numRestado2.ToString();
    }else{
        resultadoResta.text = "El resultado no puede ser menor a 0";
    }
    
    
   
}
}
