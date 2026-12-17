using UnityEngine;
using UnityEngine.Playables;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Controls the Hunter Orc's priority-based decisions.
    /// </summary>
    public sealed class Agents : OrcController
    {
        public enum AgentState
        {
            InCell,
            FreedPrisoner,
            Jailbreaker,
            Guard
        }
        [SerializeField] PlayerState playerState;
        [SerializeField] AgentState agentState;

        /// <summary>
        /// Evaluates the current context and chooses the Hunter's movement direction.
        /// </summary>
        public override CardinalDirection ChooseDirection()
        {
            switch (agentState)
            {
                case AgentState.InCell:
                    return CardinalDirection.None;

                case AgentState.FreedPrisoner:
                    if (Context.VisiblePlayer == true && playerState.IsPowered)
                    {
                        Debug.Log("Running away from scary player");
                        return MoveAway(Context.VisiblePlayer.position);
                    }
                    // Rule 2:
                    // Sword Visible -> Move Toward Sword
                    if (Context.VisibleSword == true)
                    {
                        Debug.Log("It's shivin' time!");
                        return MoveToward(Context.VisibleSword.position);
                    }
                    // Rule 3:
                    // Player Visible -> Chase Player
                    if (Context.VisiblePlayer == true)
                    {
                        Debug.Log("KILL THE WARDEN!");
                        return MoveToward(Context.VisiblePlayer.position);
                    }
                    return Wander();

                case AgentState.Jailbreaker:
                    break;

                case AgentState.Guard:
                    break;
            }
            Debug.Log("Wandering..");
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
