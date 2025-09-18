using UnityEngine;

public class BirdScript : MonoBehaviour
{
   public Rigidbody2D myRigidbody;
   public float flapStrength;
      public LogicScript logic;
      public bool birdIsAlive = true;
    void Start()
    {
          logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
     

    }

   
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) == true || Input.touchCount > 0 && birdIsAlive)
        {
             myRigidbody.linearVelocity = Vector2.up * flapStrength;
        }
       if (transform.position.y >21 || transform.position.y <-21){
        logic.gameOver();
        birdIsAlive =  false;
       }
    }
 private void OnCollisionEnter2D(Collision2D collision){
    logic.gameOver();
    birdIsAlive = false;
 }

}
