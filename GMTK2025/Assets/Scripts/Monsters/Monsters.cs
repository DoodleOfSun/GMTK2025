using UnityEngine;

using UnityEngine.UI;

public class Monsters : MonoBehaviour
{
    public float hp;
    public float attackPoint;
    public float attackSpeed;
    public Coroutine attackCoroutine;
    public bool isFighting = false;

    public int rewardGold;

    public Slider hpBar;

    public float maxHP;

    public void HPBar()
    {
        hpBar.gameObject.SetActive(GameManagerForGameScene.instance.enemyHPBarToggle.isOn);
        hpBar.value = (float)hp / (float)maxHP;
    }

    public virtual void Attack()
    {

    }

    public void CheckingDie()
    {
        if (hp <= 0)
        {
            GameManagerForGameScene.instance.killCount++;
            Player.Instance.FightDone();
            Player.Instance.gold += rewardGold;
            Debug.Log("골드 획득하여 현재 골드 : " + Player.Instance.gold);
            Destroy(gameObject);
        }
    }

    public virtual void Damaged()
    {
        hp -= Player.Instance.power;
    }
}
