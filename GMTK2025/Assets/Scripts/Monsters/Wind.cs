using UnityEngine;
using System.Collections;   

public class Wind : Monsters    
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

    // 모든 공격 함수를 실행시키는 부모 클래스의 가상 함수를 구현화한 함수
    // 반드시 Update에서 실행되어야 계속 공격할 수 있음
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
