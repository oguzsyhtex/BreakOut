using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed;
    private float limitX = 7.19f;

    private void Update()
    {
        var input = Input.GetAxis("Horizontal");

        var position = transform.position;
        position.x += input*speed*Time.deltaTime;
        position.x = Mathf.Clamp(position.x, -limitX, limitX);
        transform.position = position;

        
    }
   
}
