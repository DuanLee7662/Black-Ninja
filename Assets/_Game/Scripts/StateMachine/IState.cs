using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IState
{
    void OnEnter(Enermy enermy);
    void OnExecute(Enermy enermy);
    void OnExit(Enermy enermy);
    
}
