using UnityEngine;
using UnityEngine.UI;

public class Coins : MonoBehaviour
{
    [SerializeField] private int _coins;

    [SerializeField] private Text _coinsText;
    public int GetCoins()
    {
        return _coins;
    }

    private void Start()
    {
        UpdateUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coins"))
        {
            AddCoins(1);
            Destroy(other.gameObject);
        }
    }

    public void AddCoins(int amount)
    {
        _coins += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        _coinsText.text = _coins.ToString();
    }
}
