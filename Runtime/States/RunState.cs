using UnityEngine;

public class RunState : PlayerState
{
    public RunState(PlayerStateMachine stateMachine, PlayerMovement controller) 
        : base(stateMachine, controller) { }

    public override void Enter()
    {
       Controller.desiredMoveSpeed = Controller.runSpeed; // no RunState
        Controller.moveAcceleration = Controller.runAcceleration;
        Controller.moveDecceleration = Controller.runDecceleration;

    }

    public override void HandleInput()
    {
        var input = Controller.InputData;

        if (!input.Run)
        {
            StateMachine.TransitionTo(Controller.WalkState);
            return;
        }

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