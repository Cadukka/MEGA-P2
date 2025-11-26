using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class Movimentacao : MonoBehaviour
{
    [Header("movimento horizontal")]
    public float Speed_ = 10;
    public float RotSpeed_ = 3;
    public float Dash_;
    [Header("movimento vertical")]
    public bool Grounded_;
    public float JumpForce_ = 5;
    public float gravidade_ = -0.5f;
    public float gravidadesentida =0;

    [Header("coyote buffer")]
    //public float bufferTime_;
    public float coyoteTime_;

    CharacterController CC_;
    float PeOffSetOriginal;
    float? LastGroundedTime_;
    float? LastButtonPressedTime_;
    // Start is called before the first frame update
    void Start()
    {
        CC_ = GetComponent<CharacterController>();
        PeOffSetOriginal = CC_.stepOffset;
    }

    // Update is called once per frame
    void Update()
    {
        movimento();
    }
    void movimento()
    {
        /* atualmente o metodo MOVIMENTO FAZ:
       
        - anda pra eixo Z e X
        - normaliza a velocidade das diagonais
        - analiza quanto do analogico se moveu pra refletir na velocidade
        - olhar pra direção do input
         */
        float horizontal_ = Input.GetAxis("Horizontal");
        float vertical_ = Input.GetAxis("Vertical");
        Vector3 direcao_ = new Vector3(horizontal_, 0, vertical_);
        float magnitude = Mathf.Clamp01(direcao_.magnitude) * Speed_; //aqui alem de armazenar o analigico ele evita q o analogico fique muito capado ou sem maximo
        direcao_.Normalize();


        Vector3 velocidadeY = direcao_ * magnitude; //calcula a velocidade y
        velocidadeY.y = gravidadesentida;// atribui a gravidade

        CC_.Move(velocidadeY * Time.deltaTime);

        //direção do olhar

        if (direcao_ != Vector3.zero)
        {
            Quaternion toRotation = Quaternion.LookRotation(direcao_, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, RotSpeed_ * Time.deltaTime);
        }
        //pulo
        gravidadesentida += Physics.gravity.y * Time.deltaTime;

        //coyote/buffer
        if (CC_.isGrounded)
        {
            LastGroundedTime_ = Time.time;
        }
        if (Input.GetButtonDown("Jump"))
        {
            LastButtonPressedTime_ = Time.time;
        }
        //cabo coyote

        if (Time.time - LastGroundedTime_ <= coyoteTime_)
        {
            CC_.stepOffset = PeOffSetOriginal;
            gravidadesentida = gravidade_;
            if (Time.time - LastButtonPressedTime_ <= coyoteTime_)
            {
                gravidadesentida = JumpForce_;
                LastButtonPressedTime_ = null;
                LastGroundedTime_ = null;
            }
        }
        else
        {
            CC_.stepOffset = 0;
        }


    }
}