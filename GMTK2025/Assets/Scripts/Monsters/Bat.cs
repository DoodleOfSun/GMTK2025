using UnityEngine;
using System.Collections;

public class Bat : Monsters
{
    public int evade;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        maxHP = hp;
    }

    // Update is called once per frame
    void Update()
    {
        if (isFighting)
        {
            Attack();
        }
        CheckingDie();
        HPBar();
    }
    public override void Attack()
    {
        if (attackCoroutine == null)
        {
            attackCoroutine = StartCoroutine(Attacking());
        }
    }

    private IEnumerator Attacking()
    {
        Player.Instance.Damaged(attackPoint);
        yield return new WaitForSeconds(attackSpeed);
        attackCoroutine = null;
    }

    public override void Damaged()
    {
        int randomValue = Random.Range(1, 11);
        if (randomValue <= evade)
        {
            Debug.Log("공격 회피");
        }
        else
        {
            base.Damaged();
        }
    }
}
