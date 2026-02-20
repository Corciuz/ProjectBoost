using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    CameraShake Shake;
    int currentIndex;
    Movement movement;
    

    
    
    [SerializeField]AudioClip CrashAudio;
    [SerializeField]ParticleSystem explosion;
    [SerializeField]ParticleSystem Finish;
    Light[] spot;
    LevelManager LevelManager;
    bool collisionOn=true;
public bool crash=false;
    
    void Awake(){
  currentIndex=SceneManager.GetActiveScene().buildIndex;
movement=FindObjectOfType<Movement>();
Shake=Camera.main.GetComponent<CameraShake>();
spot=GetComponentsInChildren<Light>();
LevelManager=FindObjectOfType<LevelManager>();
    }
   void Update()
    {
        Cheat();
        
    }
    public int GetSceneIndex(){
        return currentIndex;
    }
     void OnCollisionEnter(Collision other) {
        
if(movement.IsAlive){
    if(!collisionOn){return;}
        switch(other.gameObject.tag){

case "Finish":
Debug.Log("You finish the game");

movement.Disablecontrol();
Finish.Play();
StartCoroutine(LevelManager.NextLevel(currentIndex+1));

break;
case"Start":
Debug.Log("You are at start");
break;
default:
Debug.Log("You dead");
if(movement.IsAlive){
    foreach(Light y in spot){
Destroy(y);
    }
AudioSource.PlayClipAtPoint(CrashAudio,Camera.main.transform.position);
explosion.Play();

}

movement.Disablecontrol();
Shake.Play();

StartCoroutine(LevelManager.ReloadLevel());

break;
        }}
    }
    void Cheat(){
        if(Input.GetKeyDown(KeyCode.L)){
StartCoroutine(LevelManager.NextLevel(currentIndex+1));
Debug.Log("asd");
        }
        if(Input.GetKeyDown(KeyCode.C)){
collisionOn=!collisionOn;

        }
    }
    
     
    
     void OnTriggerEnter(Collider other) {
        crash=true;
        AudioSource.PlayClipAtPoint(CrashAudio,Camera.main.transform.position);
explosion.Play();
    }
}
