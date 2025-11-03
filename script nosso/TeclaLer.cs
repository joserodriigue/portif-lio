using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class TeclaLer : MonoBehaviour
{
    [SerializeField] private UnityEvent OnPressZ;
    [SerializeField] private UnityEvent OnPressEsc;
   private void Update(){
    if (Input.GetKeyDown("z")){
        OnPressZ?.Invoke();
    }
   if (Input.GetKeyDown(KeyCode.Escape)){
    OnPressEsc?.Invoke();
   }
   }
}
