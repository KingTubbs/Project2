using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ResultsScript : MonoBehaviour
{
    public TextMeshProUGUI cashText;
    public Button nextLevelButton;
    public GameObject player;
    public Sprite parkedSprite;
    private SpriteRenderer playerRenderer;

    private int totalCash;



    void Start()
    {
        playerRenderer = player.GetComponent<SpriteRenderer>();
        gameObject.SetActive(false); // hide on start
    }

    public void ShowResults(int supplyCount)
    {

        gameObject.SetActive(true);
        int cash = 7 * supplyCount;
        GameManager.Instance.AddCash(cash);
        GameManager.Instance.PlaySound(GameManager.Instance.yayClip);

        if (SceneManager.GetActiveScene().buildIndex == SceneManager.sceneCountInBuildSettings - 1)
        {
            cashText.text = $"You sold {supplyCount} Hot Dogs. You earned ${cash}! You finished with ${GameManager.Instance.totalCash}, can you get more next time?";
        }
        else
        {
            cashText.text = $"You sold {supplyCount} Hot Dogs. You earned ${cash}!";
        }






    }

    public void OnNextLevel()
    {
        Debug.Log("Next level button clicked!");
        gameObject.SetActive(false);

        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(nextSceneIndex);

    }
}
