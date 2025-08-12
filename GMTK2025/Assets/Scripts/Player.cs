using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public static Player Instance;

    public int power;

    public float speed;

    public float hp;
    public float maxHP;
    public Slider hpBar; 

    public float defense;
    public float healingPointByRhythm; // 리듬 게임으로 회복되는 체력

    public List<GameObject> roomNodeList;

    public GameObject bossRoom;

    private Animator anim;

    public int roomNodeIndex = 1;
    public bool isMoving = false;
    public bool isFighting = false;
    public bool isDie = false;

    private Vector3 previousPosition = Vector3.zero;

    private Coroutine attackCoroutine = null;

    public int loopCount = 0;

    public int gold = 0;

    public int potionCount = 0;

    public bool isShopping = false;
    public bool isBossFighting = false;
    public bool isBossMoving = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != null)
        {
            Destroy(gameObject);
        }
        anim = GetComponent<Animator>();
        anim.SetTrigger("Idle");
        roomNodeIndex = 0;
        isMoving = false;
        maxHP = hp;
    }

    // Update is called once per frame
    void FixedUpdate()
    {

    }

    void Update()
    {
        hpBar.gameObject.SetActive(GameManagerForGameScene.instance.enemyHPBarToggle.isOn);
        hpBar.value = (float)hp / (float)maxHP;

        previousPosition = transform.position;
        UsingPotion();
        Shopping();

        if (roomNodeIndex == 0 && loopCount == 3)
        {
            BossMove();
            BossFight();
        }
        else
        {
            Moving();
            FindMonsterAndFight();
        }
        CheckingDie();
        AnimDetect();
    }

    private void Shopping()
    {
        if (isShopping && !isBossFighting)
        {

            GameManagerForGameScene.instance.Shopping();
            if (Input.GetButtonDown("Jump"))
            {
                GameManagerForGameScene.instance.RandomUpgrade();
            }
        }
    }

    private void BossMove()
    {
        if (!isBossMoving && Input.GetButtonDown("Jump"))
        {
            isBossMoving = true;
        }

        else if (isBossMoving && !isBossFighting)
        {
            if (Vector3.Distance(transform.position, bossRoom.transform.position) >= 0.01f)
            {
                transform.position = Vector3.MoveTowards(transform.position, bossRoom.transform.position, speed * Time.deltaTime);
            }

            else if (Vector3.Distance(transform.position, bossRoom.transform.position) < 0.01f)
            {
                Debug.Log("보스전 시작!!");
                isBossMoving = false;
                isBossFighting = true;
            }
        }
    }

    private void BossFight()
    {
        if (isBossFighting)
        {
            Debug.Log("보스와 싸운다");
            // 플레이어 자리잡기 및 공격 애니메이션 재생
            Vector3 pos = new Vector3(bossRoom.transform.position.x -1f, bossRoom.transform.position.y, bossRoom.transform.position.z);



            // 전투
            if (attackCoroutine == null)
            {
                attackCoroutine = StartCoroutine(BossAttack());
            }


            transform.position = pos;


            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);



            if (!stateInfo.IsName("AttackRight"))
            {
                anim.SetTrigger("AttackRight");
            }

            // 보스전 로직
            Witch witch = FindAnyObjectByType<Witch>();
            witch.Attack();

            // 예: 보스의 체력 감소, 공격 등
            return;
        }
    }

    private void Moving()
    {
        // 보스방 이동
        if (roomNodeIndex == 0 && loopCount == 3)
        {
            Debug.Log("보스방 이동 로직을 이용해 이동");
            Debug.Log("룸인덱스는 : " +  roomNodeIndex);
            Debug.Log("루프카운트 : " + loopCount);
            //isMoving = true;
            //if (isMoving && Vector3.Distance(transform.position, bossRoom.transform.position) >= 0.01f)
            //{
            //    transform.position = Vector3.MoveTowards(transform.position, bossRoom.transform.position, speed * Time.deltaTime);
            //}
            //else if (isMoving && Vector3.Distance(transform.position, bossRoom.transform.position) < 0.01f)
            //{
            //    isMoving = false;
            //    isBossFighting = true;
            //}
            return;
        }

        else if (Input.GetButtonDown("Jump") && !isMoving && !isFighting && !isShopping) // !isbossfighting
        {
            Debug.Log("다음 위치로 이동");
            isMoving = true;
            if (roomNodeIndex < 7)
            {
                roomNodeIndex++;
            }
            else if (roomNodeIndex == 7)
            {

                loopCount++;
                roomNodeIndex = 0;
            }
            
        }

        else if (isMoving && Vector3.Distance(transform.position, roomNodeList[roomNodeIndex].transform.position) >= 0.01f && !isBossFighting && loopCount != 3)
        {
            transform.position = Vector3.MoveTowards(transform.position, roomNodeList[roomNodeIndex].transform.position, speed * Time.deltaTime);
        }

        else if (isMoving && Vector3.Distance(transform.position, roomNodeList[roomNodeIndex].transform.position) < 0.01f && !isBossFighting && loopCount != 3)
        {
            isMoving = false;
        }

        

    }

    private void AnimDetect()
    {
        AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);
        if (isMoving)
        {
            Vector3 direction = (transform.position - previousPosition).normalized;
            if (direction.z == 1f && !stateInfo.IsName("RunUp"))
            {
                anim.SetTrigger("RunUp");
            }
            else if (direction.z == -1f && !stateInfo.IsName("RunDown"))
            {
                anim.SetTrigger("RunDown");
            }
            else if (direction.x == 1f && !stateInfo.IsName("RunRight"))
            {
                anim.SetTrigger("RunRight");
            }
            else if (direction.x == -1f && !stateInfo.IsName("RunLeft"))
            {
                anim.SetTrigger("RunLeft");
            }
        }
        else if (!isMoving && !stateInfo.IsName("Idle") && !isFighting)
        {
            anim.SetTrigger("Idle");
        }
    }

    private void CheckingDie()
    {
        if (hp <= 0)
        {
            anim.SetTrigger("Death");
            isDie = true;
            GameManagerForGameScene.instance.GameEnded();
        }
    }

    private void FindMonsterAndFight()
    {
        //보스전
        if (isBossFighting)
        {
            Debug.Log("보스와 싸운다");
            return;
        }
        else if (!isBossFighting)
        {
            // 루프를 완료하면 잠시 멈춰서 업그레이드 한다
            if (roomNodeIndex == 0 && loopCount != 3 && loopCount != 0 && Player.Instance.gold >= 30)
            {
                Healing();
                Debug.Log("업그레이드 중");
                isShopping = true;
                return;
            }

            // 적이 없으면 다시 움직일 준비를 한다
            else if (roomNodeList[roomNodeIndex].transform.GetChild(0).transform.childCount == 0 && !Input.GetButtonDown("Jump"))
            {
                transform.position = roomNodeList[roomNodeIndex].transform.position;
                return;
            }
            else
            {
                if (!isMoving && roomNodeIndex != 0 && roomNodeList[roomNodeIndex].transform.GetChild(0).transform.childCount != 0)
                {
                    // 몬스터 앞에 자리를 잡는 로직
                    Debug.Log("몬스터 앞에 자리잡기");
                    CamFollow.instance.isFollow = true;
                    Vector3 fightPosition = Vector3.zero;
                    if (roomNodeIndex == 1 || roomNodeIndex == 5 || roomNodeIndex == 6 || roomNodeIndex == 7)
                    {
                        fightPosition =
                            new Vector3(
                                roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.position.x + 1f,
                                roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.position.y,
                                roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.position.z
                                );
                        if (!isFighting)
                        {
                            isFighting = true;
                            anim.SetTrigger("AttackLeft");
                        }
                    }
                    else if (roomNodeIndex == 3 || roomNodeIndex == 4 || roomNodeIndex == 2 || roomNodeIndex == 0 && loopCount == 3)
                    {
                        fightPosition =
                            new Vector3(
                                roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.position.x - 1f,
                                roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.position.y,
                                roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.position.z
                                );

                        if (!isFighting)
                        {
                            isFighting = true;
                            anim.SetTrigger("AttackRight");
                        }
                    }

                    this.transform.position = fightPosition;

                    // 몬스터 이름으로 컴포넌트 검색 후 싸움 걸기
                    if (roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.name.Contains("Snake"))
                    {
                        Snake snake = roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).GetComponent<Snake>();
                        snake.isFighting = true;
                    }
                    else if (roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.name.Contains("Wind"))
                    {

                        Wind wind = roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).GetComponent<Wind>();
                        wind.isFighting = true;
                    }
                    else if (roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.name.Contains("Sword"))
                    {
                        Sword sword = roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).GetComponent<Sword>();
                        sword.isFighting = true;
                    }
                    else if (roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.name.Contains("Slime"))
                    {
                        Slime slime = roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).GetComponent<Slime>();
                        slime.isFighting = true;
                    }
                    else if (roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.name.Contains("Bat"))
                    {
                        Bat bat = roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).GetComponent<Bat>();
                        bat.isFighting = true;
                    }

                    // 전투
                    if (attackCoroutine == null)
                    {
                        attackCoroutine = StartCoroutine(Attack());
                    }

                }
            }

        }

    }

    public IEnumerator BossAttack()
    {
        CamFollow.instance.isFollow = true;
        Witch witch = FindAnyObjectByType<Witch>();

        witch.Damaged();

        yield return new WaitForSeconds(0.75f);
        attackCoroutine = null;
    }

    public IEnumerator Attack()
    {
        Snake snake;
        Wind wind;
        Sword sword;
        Witch witch;
        Slime slime;
        Bat bat;

        if (isBossFighting)
        {
            Debug.Log("마녀를 공격하기  ");
            //witch = roomNodeList[roomNodeIndex].transform.GetChild(3).GetComponent<Witch>();
            //witch.Damaged();
            yield return new WaitForSeconds(0.75f);
            attackCoroutine = null;

        }


        else if (!isBossFighting)
        {


            // 몬스터 이름으로 컴포넌트 검색 후 데미지
            if (roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.name.Contains("Snake"))
            {
                snake = roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).GetComponent<Snake>();
                snake.Damaged();
            }
            else if (roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.name.Contains("Wind"))
            {
                wind = roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).GetComponent<Wind>();
                wind.Damaged();
            }
            else if (roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.name.Contains("Sword"))
            {
                sword = roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).GetComponent<Sword>();
                sword.Damaged();
            }
            else if (roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.name.Contains("Witch"))
            {
                witch = roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).GetComponent<Witch>();
                witch.Damaged();
            }
            else if (roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.name.Contains("Slime"))
            {
                slime = roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).GetComponent<Slime>();
                slime.Damaged();
            }
            else if (roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).transform.name.Contains("Bat"))
            {
                bat = roomNodeList[roomNodeIndex].transform.GetChild(0).transform.GetChild(0).GetComponent<Bat>();
                bat.Damaged();
            }


            yield return new WaitForSeconds(0.75f);
            attackCoroutine = null;
        }
        AudioManager.instance.Sword();
    }

    public void FightDone()
    {
        isFighting = false;
        CamFollow.instance.isFollow = false;
    }



    public void Healing()
    {
        hp = maxHP;
    }

    public void Damaged(float damage)
    {
        hp -= damage;
    }

    public void UsingPotion()
    {
        if (hp <= (maxHP / 2) && potionCount > 0)
        {
            potionCount--;
            float healingAmount = maxHP * 0.2f; // 포션 사용 시 체력의 20% 회복
            hp += healingAmount;
        }
    }

    public void HealingByRhythm()
    {
        Debug.Log("아싸힐했다");
        AudioManager.instance.Potion();
        hp += healingPointByRhythm;
    }
}