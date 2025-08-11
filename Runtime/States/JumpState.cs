using UnityEngine;

public class JumpState : PlayerState
{
    public JumpState(PlayerStateMachine stateMachine, PlayerMovement controller) 
        : base(stateMachine, controller) { }

    public override void Enter()
    {
        Controller.Jump();
    }

    public override void PhysicsUpdate()
    {
        Controller.Move(Controller.InputData.Move);
    }

    public override void LogicUpdate()
    {
        if (Controller.Velocity.y <= 0)
        {
            StateMachine.TransitionTo(Controller.InAirState);
        }
    }
}