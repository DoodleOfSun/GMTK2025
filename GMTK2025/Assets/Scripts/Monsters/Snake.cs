using UnityEngine;
using System.Collections;

public class Snake : Monsters
{
    public float poison;

    private Coroutine poisonCoroutine = null;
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

        if (poisonCoroutine == null)
        {
            poisonCoroutine = StartCoroutine(Poisoning());
        }
    }

    private IEnumerator Attacking()
    {
        Player.Instance.Damaged(attackPoint);
        yield return new WaitForSeconds(attackSpeed);
        attackCoroutine = null;
    }

    private IEnumerator Poisoning()
    {
        Player.Instance.Damaged(poison);
        yield return new WaitForSeconds(2f);
        poisonCoroutine = null;
    }

    public override void Damaged()
    {
        base.Damaged();
    }
}
