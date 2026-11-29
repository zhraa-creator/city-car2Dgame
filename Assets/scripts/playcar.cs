using UnityEngine;
using UnityEngine.InputSystem;

public class playcar : MonoBehaviour
{
    [SerializeField] private float movespeed = 6f;
    [SerializeField] private float turnspeed = 80f;
    [SerializeField] private Vector2 positionAtlast = new Vector2(27.8f, 17.5f);
    [SerializeField] private Vector2 positionAtlist = new Vector2(-24.6f, -17.5f );
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float drive = 0f;
        float turn = 0f;
        var keys = Keyboard.current;
       //Keyboard keys = Keyboard.current;

        if(keys ==null)  return;
        if(keys.wKey.isPressed || keys.upArrowKey.isPressed){
            drive = drive + 1f;
        }
        if(keys.sKey.isPressed || keys.downArrowKey.isPressed){
            drive = drive - 1f;
        }
         if(keys.aKey.isPressed || keys.leftArrowKey.isPressed){
            turn = turn + 1;
        }
         if(keys.dKey.isPressed || keys.rightArrowKey.isPressed){
            turn = turn - 1;
        }

        

        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x, positionAtlist.x, positionAtlast.x);
        position.y = Mathf.Clamp(position.y, positionAtlist.y, positionAtlast.y);
        transform.position = position;

        transform.Translate(Vector3.up * drive * movespeed * Time.deltaTime);
        transform.Rotate(0,0,turn * turnspeed * Time.deltaTime);
        
    }
}
