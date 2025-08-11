/*using UnityEngine;
using TMPro;

public class PlayerDebugUI : MonoBehaviour
{
    public PlayerMovement playerController;
    public TextMeshProUGUI speedText;
    public TextMeshProUGUI stateText;
    public TextMeshProUGUI groundedText;

    // Novos campos para mostrar moveSpeed, desiredMoveSpeed e FPS
    public TextMeshProUGUI moveSpeedText;
    public TextMeshProUGUI desiredMoveSpeedText;

    private void Update()
    {
        Vector3 horizontalVel = playerController.Velocity;
        horizontalVel.y = 0;

        float speed = horizontalVel.magnitude;
        speedText.text = $"Velocity: {speed:F2} m/s";

        string stateName = playerController.StateMachine.CurrentState.GetType().Name;
        stateText.text = $"Current State: {stateName}";

        bool grounded = playerController.IsGrounded;
        groundedText.text = $"Grounded: {grounded}";
        groundedText.color = grounded ? Color.green : Color.red;

        // Mostrar moveSpeed e desiredMoveSpeed
        moveSpeedText.text = $"moveSpeed: {playerController.moveSpeed:F2}";
        desiredMoveSpeedText.text = $"desiredMoveSpeed: {playerController.desiredMoveSpeed:F2}";

    }
}
*/
