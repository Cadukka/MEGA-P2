using UnityEngine;

public class VerifyImages : MonoBehaviour
{
    GameManager gameManager;
    BuyItems buyItems;
    [SerializeField] GameObject Speed;
    [SerializeField] GameObject Jump;

    private void Start()
    {
        gameManager = GameManager.Instance;
        buyItems = GetComponent<BuyItems>();

        if(gameManager.Upgradejump == true)
        {
            Jump.SetActive(true);
        }
        if (gameManager.UpgradeSp == true)
        {
            Speed.SetActive(true);
        }
    }
}
