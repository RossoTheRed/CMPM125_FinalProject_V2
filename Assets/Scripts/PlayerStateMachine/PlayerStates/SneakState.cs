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
        stateMachine.UpdatePlayerController(data);
        
    }
    public override void Exit(StateComponent nextState) {}

    public override void Update(float dt)
    {
        Vector3 horizVel = new Vector3(stateMachine.GetPlayerSpeed().x, 0f, stateMachine.GetPlayerSpeed().z);
        float speed = horizVel.magnitude;
        //Debug.Log(speed);
        if (speed>0.1f || inputChecker.moveKeys.IsPressed())
            AudioManager.Instance.PlayTrackedPlayerSFX(AudioManager.Instance.GetAudioLibrary().sfxClips["MetalFootstep"], 0.6f, 0.5f);
        exitCond1 = (inputChecker.crouchKey.IsPressed() == false && stateMachine.playerController.isCramped == false);
        exitCond2 = stateMachine.playerController.isGrounded == false; // Temporarily disregard because crouching currently puts the play in the air

        if (exitCond1) // || exitCond2)
        {
            stateMachine.TransitionState(PSM.StateId.Idle);
        }
    }
    public override void FixedUpdate(float dt)
    {
        
    }
}
