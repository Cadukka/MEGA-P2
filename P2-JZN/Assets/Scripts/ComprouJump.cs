using UnityEngine;

public class ComprouJump : Interactable
{
    [SerializeField] GameObject jumpImage;
    private void Start()
    {
        if (GameManager.Instance.Upgradejump == true)
        {
            Destroy(gameObject);
        }
    }
    public override void Interact()
    {
        if (GameManager.Instance.coins >= price)
        {
            GameManager.Instance.coins = GameManager.Instance.coins - price;
            Comprou();
            jumpImage.SetActive(true);
        }
        else { Debug.Log("Nao tem dinheiro"); }

        base.Interact();
    }
    public void Comprou()
    {
        GameManager.Instance.Upgradejump = true;
    }
}
