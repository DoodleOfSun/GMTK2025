using UnityEngine;
using System.Collections;   

public class Sword : Monsters
{
    public float defense;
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
        base.Damaged();
        hp += defense; // 방어력만큼 체력을 회복
    }
}
