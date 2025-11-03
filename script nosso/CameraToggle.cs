using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class CameraToggle : MonoBehaviour
{
    [SerializeField]private bool estaCorreto;
    public static Action<bool, bool> OnToggleChanged;
    public void Togglemudou(bool valor){
        OnToggleChanged?.Invoke(estaCorreto, valor);
    }
    
}
