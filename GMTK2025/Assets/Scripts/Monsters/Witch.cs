using System.Collections;
using UnityEngine;

public class Witch : Monsters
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
        if (hp <= 0)
        {
            Debug.Log("마녀 패배");
            Player.Instance.isBossFighting = false;
            CheckingDie();
            GameManagerForGameScene.instance.GameEnded();
        }


        HPBar();
    }

    // 모든 공격 함수를 실행시키는 부모 클래스의 가상 함수를 구현화한 함수
    // 반드시 Update에서 실행되어야 계속 공격할 수 있음
    public override void Attack()
    {
        if (attackCoroutine == null)
        {
            Debug.Log("마녀 공격");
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
