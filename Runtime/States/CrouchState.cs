using UnityEngine;

public class CrouchState : PlayerState
{
    private float _originalHeight;
    private Vector3 _originalCenter;
    private const float CrouchHeight = 1f;

    public CrouchState(PlayerStateMachine stateMachine, PlayerMovement controller) 
        : base(stateMachine, controller) { }

    public override void Enter()
    {
        _originalHeight = Controller.CharacterController.height;
        _originalCenter = Controller.CharacterController.center;

        Controller.CharacterController.height = CrouchHeight;
        Controller.CharacterController.center = new Vector3(
            _originalCenter.x, 
            CrouchHeight / 2f, 
            _originalCenter.z
        );
        Controller.desiredMoveSpeed = Controller.crouchSpeed; // no RunState
        Controller.moveAcceleration = Controller.crouchAcceleration;
        Controller.moveDecceleration = Controller.crouchDecceleration;

    }

    public override void HandleInput()
    {
        var input = Controller.InputData;

        if (!input.Crouch && CanStandUp())
        {
            if (input.Move.sqrMagnitude > 0.01f)
            {
                StateMachine.TransitionTo(Controller.WalkState);
            }
            else
            {
                StateMachine.TransitionTo(Controller.IdleState);
            }
        }
    }

    public override void PhysicsUpdate()
    {
        Controller.Move(Controller.InputData.Move);
    }

    public override void Exit()
    {
        Controller.CharacterController.height = _originalHeight;
        Controller.CharacterController.center = _originalCenter;
    }

    private bool CanStandUp()
    {
        float checkDistance = (_originalHeight - CrouchHeight) * 0.9f;
        Vector3 start = Controller.transform.position + Vector3.up * CrouchHeight;
        return !Physics.Raycast(start, Vector3.up, checkDistance);
    }
}