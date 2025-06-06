using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState : IState
{
    float timer;
    float randomTime;

//tạo hàm OnEnter để xử lý logic khi vào trạng thái Idle
    public void OnEnter(Enermy enermy)
    {
        enermy.StopMoving();
        timer = 0;
        randomTime = Random.Range(2.5f, 4f);

    }

//tạo hàm OnExecute để xử lý logic cho trạng thái Idle
    public void OnExecute(Enermy enermy)
    {
        timer += Time.deltaTime;
        
        if (timer >= randomTime)
        {
            enermy.ChangeState(new PatronState());
        }
        
    }

//tạo hàm OnExit để xử lý logic khi ra khỏi trạng thái Idle
    public void OnExit(Enermy enermy)
    {
        
    }
}
