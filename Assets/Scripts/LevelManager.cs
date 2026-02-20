using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
   CollisionHandler collisionHandler;
   [SerializeField]AudioClip CrashAudio;
   [SerializeField]AudioClip FinishAudio;
   [SerializeField]int LoadDelay=2;
   
    void Start()
    {
        collisionHandler=FindObjectOfType<CollisionHandler>();
        
    }

   
    void Update()
    {
        
    }
    public void retry(){
       
SceneManager.LoadScene(2);
    }
    public void Quit(){
        Application.Quit();
    }
    public void loadgame(){
SceneManager.LoadScene(2);
    }
    public void menu(){
        SceneManager.LoadScene(0);
    }
      public IEnumerator ReloadLevel(){
        yield return new WaitForSecondsRealtime(LoadDelay);
        SceneManager.LoadScene(1);
        gameObject.SetActive(true);
    }
    public IEnumerator NextLevel(int SceneIndex){
        AudioSource.PlayClipAtPoint(FinishAudio,Camera.main.transform.position);
        yield return new WaitForSecondsRealtime(LoadDelay);
       
        if(collisionHandler.crash){
            
SceneIndex=SceneIndex-1;


        }
        if(SceneIndex==SceneManager.sceneCountInBuildSettings){
SceneIndex=0;
        }
        SceneManager.LoadScene(SceneIndex);
       }
}
