using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePlayState : State
{
    private GameFSM _stateMachine;
    private GameController _controller;
    private GameObject _playerCharacter;

    public GamePlayState (GameFSM stateMachine, GameController controller)
    {
        _stateMachine = stateMachine;
        _controller = controller;
    }

    public override void Enter()
    {
        base.Enter();
        _playerCharacter = GameObject.Find("PlayerCharacter");
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void FixedTick()
    {
        base.FixedTick();
    }

    public override void Tick()
    {
        base.Tick();
        if (_controller.Input.IsTapPressed == true)
        {
            _stateMachine.ChangeState(_stateMachine.EndedState);
        }
        else if(StateDuration >= _controller.TapLimitDuration)
        {
            _stateMachine.ChangeState(_stateMachine.EndedState);
        }
        else if (_playerCharacter == null)
        {
            _stateMachine.ChangeState(_stateMachine.EndedState);
        }
    }

    public void LoseState()
    {
        _stateMachine.ChangeState(_stateMachine.EndedState);
    }
}
