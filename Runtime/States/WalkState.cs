using UnityEngine;

public class WalkState : PlayerState
{
    public WalkState(PlayerStateMachine stateMachine, PlayerMovement controller) 
        : base(stateMachine, controller) { }

    public override void Enter()
    {
        Controller.desiredMoveSpeed = Controller.walkSpeed; // no WalkState
        Controller.moveAcceleration = Controller.walkAcceleration;
        Controller.moveDecceleration = Controller.walkDecceleration;
    }

    public override void HandleInput()
    {
        var input = Controller.InputData;

        if (input.Jump && Controller.CanJump())
        {
            StateMachine.TransitionTo(Controller.JumpState);
            return;
        }

        if (input.Crouch)
        {
            StateMachine.TransitionTo(Controller.CrouchState);
            return;
        }

        if (input.Move.sqrMagnitude <= 0.01f)
        {
            StateMachine.TransitionTo(Controller.IdleState);
            return;
        }

        if (input.Run)
        {
            StateMachine.TransitionTo(Controller.RunState);
        }
    }

    public override void PhysicsUpdate()
    {
        Controller.Move(Controller.InputData.Move);
    }

    public override void LogicUpdate()
    {
        CheckGroundedTransition();
    }
}