using UnityEngine;

public class CoinContour : MonoBehaviour
{
    public GameObject coin;

    private void Update()
    {
        transform.position = coin.transform.position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision != null)
        {
            if (collision.gameObject.CompareTag("Coin"))
            {
                GetComponent<SpriteRenderer>().color = Color.green;
            }
        }
    }
}
