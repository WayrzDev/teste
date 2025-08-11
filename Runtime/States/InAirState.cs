using UnityEngine;

public class InAirState : PlayerState
{
    public InAirState(PlayerStateMachine stateMachine, PlayerMovement controller) 
        : base(stateMachine, controller) { }

    public override void PhysicsUpdate()
    {
        Controller.Move(Controller.InputData.Move);
    }

    public override void LogicUpdate()
    {
        if (Controller.IsGrounded)
        {
            var input = Controller.InputData;

            if (input.Move.sqrMagnitude > 0.01f)
            {
                CheckMovementInputTransition(input.Move);
            }
            else
            {
                StateMachine.TransitionTo(Controller.IdleState);
            }
        }
    }

    public override void Exit()
    {
        Controller.Velocity = new Vector3(
            Controller.Velocity.x,
            0f,
            Controller.Velocity.z
        );
    }
}