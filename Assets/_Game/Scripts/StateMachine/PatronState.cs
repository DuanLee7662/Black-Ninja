using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatronState : IState
{

    float timer;
    float randomTime;

    //tạo hàm OnEnter để xử lý logic khi vào trạng thái Patron
    public void OnEnter(Enermy enermy)
    {
        timer = 0;
        randomTime = Random.Range(3f, 6f);
    }

    //tạo hàm OnExecute để xử lý logic cho trạng thái Patron
    public void OnExecute(Enermy enermy)
    {
        timer += Time.deltaTime;

        if (enermy.Target != null)
        {
            //đổi hướng của enermy theo hướng của target
            enermy.ChangeDirection(enermy.Target.transform.position.x > enermy.transform.position.x);
            if (enermy.IsTargetInRange())
            {
                enermy.ChangeState(new AttackState());
            }
            else
            {
                enermy.Moving();
            }

        }

        else
        {
            if (timer < randomTime)
            {
                enermy.Moving();
            }
            else
            {
                enermy.ChangeState(new IdleState());
            }
        }





    }

    public void OnExit(Enermy enermy)
    {

    }
}
