using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackState : IState
{
    float timer = 0;

    //tạo hàm OnEnter để xử lý logic khi vào trạng thái Attack
    public void OnEnter(Enermy enermy)
    {
        if (enermy.Target != null)
        {
            //đổi hướng của enermy theo hướng của target
            enermy.ChangeDirection(enermy.Target.transform.position.x > enermy.transform.position.x);
            enermy.StopMoving();
            enermy.Attack();
        }
        timer = 0;
    }

//tạo hàm OnExecute để xử lý logic cho trạng thái Attack
    public void OnExecute(Enermy enermy)
    {
        timer += Time.deltaTime;
        if (timer >= 1.5f)
        {
            enermy.ChangeState(new PatronState());
        }
    }

    public void OnExit(Enermy enermy)
    {
        
    }
}
