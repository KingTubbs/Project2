using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class PlayerCollision : MonoBehaviour
{

    public SpriteRenderer standSprite;
    public GameObject nextLevelButton;

    public ResultsScript resultsScript;

    public ParticleSystem explosionEffect;

    public TMP_Text supplyText;
    private bool touchingGoal;
    private bool touchingRim;

    public Sprite[] hotDogStandSprites;
    public Sprite hotDogStandParkSprite;

    public int supplies = 0;
    public int maxSupplies = 7;

    public float collisionCooldown = 1f;

    private bool canLoseSupplies = true;


    private SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        touchingGoal = false;
        touchingRim = false;

        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {

        UpdateStandSprite();
        Debug.Log($"Text being set to: Supplies: {supplies}/7");
        supplyText.text = $"Supplies: {supplies}/7";
        if (supplyText == null)
        {
            Debug.LogWarning("SupplyText is not assigned!");
        }

        if (touchingGoal && !touchingRim)
        {
            Debug.Log("inside goal");
            nextLevelButton.SetActive(true);
        }
        else
        {
            nextLevelButton.SetActive(false);
        }


    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle") && canLoseSupplies)
        {
            Debug.Log("hit obstacle");
            supplies = Mathf.Max(supplies - 1, 0);

            if (explosionEffect != null)
            {
                explosionEffect.Play();
            }

            GameManager.Instance.PlayRandomCrash();

            StartCoroutine(SupplyLossCooldown());
            //starts the cooldown process
            //IEnumerator used for coroutines, 
            // basically lets you do stop and go functions without freezing your game
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Pickup"))
        {
            if (supplies < maxSupplies)
            {
                supplies++;
                Debug.Log("Supplies:" + supplies);
                Destroy(other.gameObject);
            }
        }

        if (other.CompareTag("Goal"))
        {
            touchingGoal = true;
        }

        if (other.CompareTag("Rim"))
        {
            touchingRim = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Goal"))
        {
            touchingGoal = false;
        }

        if (other.CompareTag("Rim"))
        {
            touchingRim = false;
        }
    }



    void UpdateStandSprite()
    {
        if (standSprite.sprite != hotDogStandParkSprite)
        {
            int index = Mathf.Clamp(supplies, 0, maxSupplies);
            standSprite.sprite = hotDogStandSprites[index];
        }
        
    }


    public void NextLevel()
    {
        Debug.Log("Next Level");
        resultsScript.ShowResults(supplies);
        standSprite.sprite = hotDogStandParkSprite;

    }

    private IEnumerator SupplyLossCooldown()
        {
            canLoseSupplies = false;
            yield return new WaitForSeconds(collisionCooldown);
            canLoseSupplies = true;
        }
}
