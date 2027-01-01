using UnityEngine;

namespace OneButtonPlatformingGame.Scripts.PlayerStates
{
    public class SUpperCut : PlayerState
    {
        public override void OnEnter()
        {
            base.OnEnter();
            player.cumulState.isGrounded = false;
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
        }
    }
}