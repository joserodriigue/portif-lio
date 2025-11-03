using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LoadScene : MonoBehaviour
{
   public void MudaDeCena(int index){
    StartCoroutine(MudaDeCenaRotina(index));
    
   }
   IEnumerator MudaDeCenaRotina(int index){
    AsyncOperation ao = SceneManager.LoadSceneAsync (index);
    Scene scenaAtual = SceneManager.GetActiveScene();
    while (!ao.isDone) {
                yield return null;
            }
            SceneManager.UnloadSceneAsync(scenaAtual);
            SceneManager.SetActiveScene(SceneManager.GetSceneByBuildIndex(index));
            yield return null;
}
}
