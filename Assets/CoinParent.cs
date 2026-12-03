using UnityEngine;

public class CoinParent : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    bool GameOver = false;
    [SerializeField] GameObject UI;

    // Update is called once per frame
    void Update()
    {
        GameOver = true;
        foreach (Transform child in transform)
        {
            if (child.gameObject.activeSelf)
            {
                GameOver = false;
            }
        }
        if (GameOver)
        {
            Debug.Log("GAME OVER EVERYONE DEAD");
            UI.SetActive(true);
        }
    }
}
