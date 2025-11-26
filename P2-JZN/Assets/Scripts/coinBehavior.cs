using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class coinBehavior : MonoBehaviour
{
    public string playerTag = "Player"; //Tag do player
    [SerializeField] private float SpinSpeed = 200f; //Rodar a moeda
    public bool coletado = false; //Se pegou a moeda

    // Update is called once per frame
    void Update()
    {
      transform.Rotate(0,0,SpinSpeed*Time.deltaTime);  
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            coletado=true;
            GameManager.Instance.coins++;
            Destroy(gameObject);        
        }
    }
}
