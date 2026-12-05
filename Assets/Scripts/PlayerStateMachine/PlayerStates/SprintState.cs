using UnityEngine;
using System.Collections;

using PSM = PlayerStateMachine;

public class SprintState : StateComponent<PlayerStateMachine>
{
    PlayerInputChecker inputChecker;
    StaminaController staminaController;

    PSM.ControllerData data = new PSM.ControllerData { moveSpeed = 18 };
    float stamDrainAmount = 1;
    float stamDrainInterval = 0.1f;

    public SprintState(PlayerStateMachine machine) : base(machine)
    {
        inputChecker = stateMachine.InputChecker;
        staminaController = stateMachine.StaminaController;
    }
    public override void Enter(StateComponent previousState)
    {
        stateMachine.UpdatePlayerController(data);
        staminaController.Drain_Start(this.stamDrainAmount, this.stamDrainInterval);
    }
    public override void Exit(StateComponent nextState)
    {
        staminaController.Drain_Stop();
    }
    public override void Update(float dt)
    {
        Vector3 horizVel = new Vector3(stateMachine.GetPlayerSpeed().x, 0f, stateMachine.GetPlayerSpeed().z);
        float speed = horizVel.magnitude;
        //Debug.Log(speed);
        if (speed>0.1f || inputChecker.moveKeys.IsPressed()) {
            
            AudioManager.Instance.PlayTrackedPlayerSFX(AudioManager.Instance.GetAudioLibrary().sfxClips["MetalFootstep"], 1f, 0.3f);
        }
        if (inputChecker.sprintKey.IsPressed() == false || staminaController.HaveStamina(stamDrainAmount) == false)
        {
            stateMachine.TransitionState(PSM.StateId.Idle);
        }

        if (inputChecker.moveKeys.WasReleasedThisFrame() && inputChecker.moveKeys.IsPressed() == false)
        {
            staminaController.Drain_Stop();
        } else if (inputChecker.moveKeys.WasPressedThisFrame() && inputChecker.moveKeys.IsPressed())
        {
            staminaController.Drain_Start(this.stamDrainAmount, this.stamDrainInterval);
        }
    }
    public override void FixedUpdate(float dt)
    {
        
    }
}
