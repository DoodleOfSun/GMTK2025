using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameManagerForGameScene : MonoBehaviour
{
    public static GameManagerForGameScene instance;

    public Toggle playerUIToggle;
    public Toggle enemyHPBarToggle;
    public GameObject playerUI;
    public GameObject shopUI;

    //public Text playerPowerText;
    //public Text playerScoreText;
    //public Text leftZombieText;
    public Text potionText;
    public Text upgradeText;
    public Text leftUpgradeCountText;
    public Text howToPlay;
    public Text goldText;
    public GameObject rhythm;
    public Image rhythmImage;
    public float moveRhythmSpeed;


    public int playerScore;
    public int killCount;

    public GameObject resultPanel;
    private Coroutine rhythmCoroutine = null;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerUIToggle.isOn = StartInfoManager.instance.isPlayerUI;
        enemyHPBarToggle.isOn = StartInfoManager.instance.isEnemyHPBar;
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        playerScore = 0;
        killCount = 0;
        resultPanel.SetActive(false);
        shopUI.SetActive(false);
        rhythm.SetActive(false);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (CamFollow.instance.isFollow && !rhythm.activeSelf)
        {
            rhythm.SetActive(true);
        }
        else if(!CamFollow.instance.isFollow && rhythm.activeSelf)
        {
            rhythm.SetActive(false);
        }

        if (rhythm.activeSelf && rhythmCoroutine == null)
        {
            rhythmCoroutine = StartCoroutine(RhythmeGame());
        }
        //if (killCount >= 100)
        //{
        //    GameEnded();
        //}
        if (!Player.Instance.isFighting && !Player.Instance.isShopping)
        {
            howToPlay.enabled = true;
        }
        else
        {
            howToPlay.enabled = false;
        }
        Toggle();
        InitText();
        Shopping();
    }

    private void Toggle()
    {
        if (playerUIToggle.isOn)
        {
            playerUI.SetActive(true);
        }
        else if (!playerUIToggle.isOn)
        {
            playerUI.SetActive(false);
        }
    }

    private void InitText()
    {
        //playerPowerText.text = "Power : " + Player.Instance.power.ToString();
        //playerScoreText.text = "Score : " + playerScore.ToString();
        //leftZombieText.text = "Zombies Left : " + (100 - killCount).ToString();

        potionText.text = "x" + Player.Instance.potionCount.ToString();
        goldText.text = "Gold : " + Player.Instance.gold.ToString();
    }

    public void Shopping()
    {
        if (Player.Instance.loopCount != 3 && Player.Instance.loopCount != 0 && Player.Instance.roomNodeIndex == 0)
        {
            shopUI.SetActive(true);
        }
    }

    public int powerScore()
    {
        return Player.Instance.power * 500;
    }

    public int killScore()
    {
        return killCount * 1500;
    }

    public void GameEnded()
    {
        AudioManager.instance.AllSourceStop();
        CamFollow.instance.isShake = false;
        Time.timeScale = 0f;
        howToPlay.text = "";
        resultPanel.SetActive(true);
    }

    public void RandomUpgrade()
    {
        if (Player.Instance.gold >= 30)
        {
            leftUpgradeCountText.text = "Gold Left : " + Player.Instance.gold.ToString();
            int random = Random.Range(0, 3);

            if (random == 0)
            {
                UpgradeAttack();
            }

            else if (random == 1)
            {
                UpgradeDefense();
            }
            else if (random == 2)
            {
                MakingPotion();
            }


            Player.Instance.gold -= 30;
        }
        else if (Player.Instance.gold < 30)
        {
            Player.Instance.isShopping = false;
            shopUI.SetActive(false);
        }
    }

    public void UpgradeAttack()
    {
        upgradeText.text = "Power Upgrade : " + Player.Instance.power.ToString() + " -> " + (Player.Instance.power + 1).ToString();
        Player.Instance.power++;
    }
    public void UpgradeDefense()
    {
        upgradeText.text = "Defense Upgrade : " + Player.Instance.defense.ToString() + " -> " + (Player.Instance.defense + 1).ToString();
        Player.Instance.defense++;
    }
    public void MakingPotion()
    {
        upgradeText.text = "Potion Upgrade : " + Player.Instance.potionCount.ToString() + " -> " + (Player.Instance.potionCount + 1).ToString();
        Player.Instance.potionCount++;
    }

    public IEnumerator RhythmeGame()
    {
        bool isButtonDown = false;
        // Reset to -1000
        Vector2 startPos = new Vector2(-1000f, rhythmImage.rectTransform.anchoredPosition.y);
        Vector2 endPos = new Vector2(1000f, rhythmImage.rectTransform.anchoredPosition.y);
        rhythmImage.rectTransform.anchoredPosition = startPos;

        // Move towards 1000
        while (rhythmImage.rectTransform.anchoredPosition.x < 1000f)
        {
            rhythmImage.rectTransform.anchoredPosition += Vector2.right * moveRhythmSpeed * Time.deltaTime;
            if (isButtonDown)
            {

            }
            else if (rhythmImage.rectTransform.anchoredPosition.x >= -200f && rhythmImage.rectTransform.anchoredPosition.x <= 200f && Input.GetMouseButtonDown(0) && !isButtonDown)
            {
                isButtonDown = true;
                Player.Instance.HealingByRhythm();
            }
            yield return null;
        }

        rhythmCoroutine = null;
    }
}
