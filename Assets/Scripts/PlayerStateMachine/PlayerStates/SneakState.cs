using UnityEngine;

using PSM = PlayerStateMachine;

public class SneakState : StateComponent<PlayerStateMachine>
{
    PlayerInputChecker inputChecker;
    StaminaController staminaController;

    PSM.ControllerData data = new PSM.ControllerData { height = PlayerController.Height.Crouch, moveSpeed = 6 };
    
    bool exitCond1;
    bool exitCond2;

    public SneakState(PlayerStateMachine machine) : base(machine)
    {
        inputChecker = stateMachine.InputChecker;
        staminaController = stateMachine.StaminaController;

    }
    public override void Enter(StateComponent previousState)
    {
        Debug.Log("In Sneak!");
        stateMachine.UpdatePlayerController(data);
        
    }
    public override void Exit(StateComponent nextState) {}

    public override void Update(float dt)
    {
        exitCond1 = (inputChecker.crouchKey.IsPressed() == false && stateMachine.playerController.isCramped == false);
        exitCond2 = stateMachine.playerController.isGrounded == false; // Temporarily disregard because crouching currently puts the play in the air

        if (exitCond1) // || exitCond2)
        {
            stateMachine.TransitionState(PSM.StateId.Idle);
        }
    }
    public override void FixedUpdate(float dt)
    {
        if (stateMachine.rigidBody.linearVelocity.magnitude>0.1f)
            AudioManager.Instance.PlayTrackedPlayerSFX(AudioManager.Instance.GetAudioLibrary().sfxClips["MetalFootstep"], 1.5f);
    }
}
