using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    #region PLayer Variables
    //Publics
    public float speed = 3f; //Deixamos public para upgrades acessarem
    public int life = 3; //Mesma coisa do speed

    //Privates
    private float xVelocity, yVelocity, zVelocity;
    private Vector3 playerDirection; //Vector 3 to define playerDirection

    //Serialized
    [SerializeField] private CharacterController charCC;

    coinBehavior coinBehavior;
    #endregion

    #region Chao/Pulo
    [Header("checa chao")]
    public LayerMask whatisground;
    public bool grounded;

    [Header("pulo")]
    public float jumpForce_;
    public float jumpCooldown_;
    public float airMultiplier_;
    bool readyToJump_;

    #endregion

    #region Camera Variables
    //Public
    float pitch = 0f; //Angulação Y da câmera

    //Serialized
    [SerializeField] float sensivity; //Sensibilidade do movimento
    [SerializeField] private Transform camTransform;
    #endregion

    #region Interactables Variables
    //Public
    public Image crosshair; //Referencia da Crsshair para alterá-la

    //Private
    LayerMask interactable; //Referencia da Layer de itens
    Interactable targetInteractable; //Referecia do Script dos intragiveis

    //Serialized
    float range = 3f;       //Longitude da interação
    float seeingRange = 6f; //Longitude da visão
    [SerializeField] TMP_Text itemText; //Referecia do texto do item
    #endregion

    private void Start()
    {
        GameManager.Instance.playerTransform = transform;
        charCC = GetComponent<CharacterController>(); //Automaticamente pega o CharacterChontroler
     
        //Desaparece o cursor, e o prende na tela
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        //Define a Layer dos itens
        interactable = LayerMask.GetMask("Interactable");

        speed = GameManager.Instance.playerspeed;
    }
    private void Update()
    {
        //Camera
        #region Mouse/Camera movement
        //Varriaveis que pegam movimento do mouse
        float mouseX = Input.GetAxis("Mouse X") * sensivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensivity * Time.deltaTime;

        //Trabalho da rotação:
        pitch -= mouseY; // Define movimento vertical
        pitch = Mathf.Clamp(pitch, -85f, 85f); // Limita a rotação

        //O movimento
        camTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        #endregion

        //Player
        #region Player Movement
        //Horizontal rotation
        transform.Rotate(Vector3.up * mouseX);

        //Movement via Character Controller
        xVelocity = Input.GetAxisRaw("Horizontal");
        zVelocity = Input.GetAxisRaw("Vertical");

        //Defining Vectors3 to use in playerDirection
        Vector3 forward = transform.forward.normalized;
        Vector3 right = transform.right.normalized;
        Vector3 up = transform.up.normalized;

        //Defining player Direction, using the Vectors3 above
        playerDirection = (forward * zVelocity + right * xVelocity).normalized * speed;

        //Pulo
        #region Pulo

        if(GameManager.Instance.Upgradejump == true) 
        { 
            if (charCC.isGrounded)
            {
                yVelocity = 0f;
            }
            else
            {
                yVelocity -= 9.81f * Time.deltaTime;
            }
            if (Input.GetButtonDown("Jump") && charCC.isGrounded) 
            {
                yVelocity = jumpForce_;
            }
        }
        //Using the direction to move the player via Character Controller
        charCC.Move(new Vector3(playerDirection.x, yVelocity, playerDirection.z) * Time.deltaTime);
        #endregion

        #endregion

        //Interactables
        #region Interactables

        RaycastHit hit; //Raycast para pegar itens


        if (Physics.Raycast(camTransform.transform.position,
                        camTransform.forward,
                        out hit,
                        range,
                        interactable))  //Se estiver no range de interagir
        {
            if (targetInteractable == null) //Se nao estiver olhando para um interagível
            {
                targetInteractable = hit.collider.GetComponent<Interactable>(); //o interagível é o que foi colidido
                itemText.text = targetInteractable.interactableName; //Muda texto
            }
            else
            {
                if (Input.GetKeyDown(KeyCode.E)) //Se apertar 'E'
                {
                    hit.collider.gameObject.GetComponent<Interactable>().Interact(); //Interage
                    speed = GameManager.Instance.playerspeed;
                }
                crosshair.color = Color.green; //muda cor para verde
            }

        }
        else if (Physics.Raycast(camTransform.transform.position,
                        camTransform.forward,
                        out hit,
                        seeingRange,
                        interactable)) //Se identificar um interagível, mas não o range de interagir 
        {
            itemText.text = " "; //Não mostra nenhum nome
            crosshair.color = Color.yellow; //Muda a cor para amarelo
            targetInteractable = null; //O Interagível é nulo (Para não poder pegar de longe)
        }
        else
        {
            itemText.text = " "; //Não mostra nenhum nome
            crosshair.color = Color.red; //Muda a cor para vermelho
            targetInteractable = null;  //O Interagível é nulo
        }
        #endregion
    }


    //Talvez isso esteja de enfeite, mas tá funcionando assim...
    public void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Coin"))
        {
            coinBehavior = hit.gameObject.GetComponent<coinBehavior>();
            coinBehavior.coletado = true;
            GameManager.Instance.coins++;
            Destroy(gameObject);
        }
    }


    public void Interact(GameObject hit)
    {
        if (targetInteractable == null) //Se nao existir interagível no range
        {
            targetInteractable = hit.GetComponent<Interactable>();
            itemText.text = targetInteractable.interactableName; //Muda texto
        }
        else
        {
            hit.GetComponent<Interactable>().Interact(); //Interage
        }
    }
}

