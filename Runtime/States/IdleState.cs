using UnityEngine;

public class IdleState : PlayerState
{
    public IdleState(PlayerStateMachine stateMachine, PlayerMovement controller) 
        : base(stateMachine, controller) { }

         public override void Enter()
    {
        // Deseja que a velocidade alvo seja zero quando parado
       // Controller.desiredMoveSpeed = 0f;
    }
    public override void HandleInput()
    {
        var input = Controller.InputData;

        if (input.Move.sqrMagnitude > 0.01f)
        {
            CheckMovementInputTransition(input.Move);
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
        }
    }

    public override void LogicUpdate()
    {
        CheckGroundedTransition();
        
          Controller.Move(Vector2.zero);
    }
}