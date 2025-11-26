using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class UiManager : MonoBehaviour
{
    public TextMeshProUGUI CoinsText;
    public GameObject SpdUpIcon;
    public GameObject JmpUpIcon;

    public GameManager gameManager;
    private void Start()
    {
        gameManager = GetComponent<GameManager>();
    }
    // Update is called once per frame
    void Update()
    {
        CoinsText.text = GameManager.Instance.coins+"  moedas!";
        
    }
}
