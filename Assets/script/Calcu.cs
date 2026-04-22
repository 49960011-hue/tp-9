using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Calcu:MonoBehaviour
{
    public TMP_InputField Input_num1; 
    public TextMeshProUGUI txt_resultado;
    public TMP_InputField Input_Num2; 
    void Start()
    {
        
    }

    public void ShowNumSquare()
    {
    int num1 =int.Parse( Input_num1.text);
    int num2 =int.Parse( Input_Num2.text);
    int resultado= num1-num2;
    txt_resultado.text=( resultado).ToString();
    }
}
