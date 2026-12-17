using UnityEngine;
using UnityEngine.Playables;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Controls the Hunter Orc's priority-based decisions.
    /// </summary>
    public sealed class HunterOrc : OrcController
    {
        [SerializeField] PlayerState playerState;
        /// <summary>
        /// Evaluates the current context and chooses the Hunter's movement direction.
        /// </summary>
        public override CardinalDirection ChooseDirection()
        {
            // Rule 1:
            // Powered Player Visible -> Flee Directly Away
            if (Context.VisiblePlayer == true && playerState.IsPowered)
            {
                Debug.Log("AHHHHHHHHHHHH RUN AWAY");
                return MoveAway(Context.VisiblePlayer.position);
            }
                // Rule 2:
                // Sword Visible -> Move Toward Sword
            if (Context.VisibleSword == true)
            {
                Debug.Log("ooo a sword!");
                return MoveToward(Context.VisibleSword.position);
            }
                // Rule 3:
                // Player Visible -> Chase Player
            if (Context.VisiblePlayer == true)
            {
                Debug.Log("I'm gonna getcha!");
                return MoveToward(Context.VisiblePlayer.position);
            }
            // Rule 4:
            // Otherwise Wander
            // Debug.Log("Wandering...");
            return Wander();
        }

        /// <summary>
        /// Allows reversal while fleeing from a visible powered player.
        /// </summary>
        public override bool AllowReverse()
        {
            return PlayerState.Instance != null
                && PlayerState.Instance.IsPowered
                && Context.VisiblePlayer != null;
        }
    }
}
