using UnityEngine;

public class Fortune : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Coins coins = other.GetComponent<Coins>();

            if (coins.GetCoins() >= 5)//виправлено не п*ять а більше або дорівнює бо це ціна однієї гри
            {
                int randomNumber = Random.Range(1, 6);//у юніті свій рандом

                switch (randomNumber)
                {
                    case 1:
                        coins.AddCoins(5);
                        break;

                    case 2:
                        coins.AddCoins(-5);//сюди можливість мінсувати
                        break;

                    case 3:
                        coins.AddCoins(15);
                        break;

                    case 4:
                        coins.AddCoins(-15);
                        break;

                    case 5:
                        coins.AddCoins(100);
                        break;
                }
            }
        }
    }
}