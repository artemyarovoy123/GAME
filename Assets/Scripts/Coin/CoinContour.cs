using UnityEngine;

public class CoinContour : MonoBehaviour
{
    public GameObject coin;

    private void Update()
    {
        transform.position = coin.transform.position;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision != null)
        {
            if (collision.gameObject.CompareTag("Coin"))
            {
                GetComponent<SpriteRenderer>().color = Color.green;
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision != null)
        {
            if (collision.gameObject.CompareTag("Coin"))
            {
                GetComponent<SpriteRenderer>().color = Color.white;
            }
        }
    }
}
