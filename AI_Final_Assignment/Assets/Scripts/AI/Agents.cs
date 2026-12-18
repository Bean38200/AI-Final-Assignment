using System.Collections;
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
        [SerializeField] public GameObject AgentCell;
        public int index = 0;

        /// <summary>
        /// Evaluates the current context and chooses the Agents state and movement direction.
        /// </summary>
        public override CardinalDirection ChooseDirection()
        {
            switch (agentState)
            {
                case AgentState.InCell:
                    if(!Context.VisibleCell)
                    {
                        agentState = AgentState.FreedPrisoner;
                        break;
                    }
                    return CardinalDirection.None;

                case AgentState.FreedPrisoner:
                    //Run away from powered visible player
                    if (Context.VisiblePlayer == true && playerState.IsPowered)
                    {
                        return MoveAway(Context.VisiblePlayer.position);
                    }
                    //Runs away from visible guard
                    if (Context.VisibleGuard)
                    {
                        return MoveAway(Context.VisibleGuard.position);
                    }
                    //grabs the sword if it can see it
                    if (Context.VisibleSword == true)
                    {
                        return MoveToward(Context.VisibleSword.position);
                    }
                    //runs towards the player if they see it
                    if (Context.VisiblePlayer == true)
                    {
                        return MoveToward(Context.VisiblePlayer.position);
                    }
                    return Wander();

                case AgentState.Jailbreaker:
                    //Runs away from the player if they see it
                    if (Context.VisiblePlayer)
                    {
                        return MoveAway(Context.VisiblePlayer.position);
                    }
                    //Moves towards a locked cell if they can see it
                    if (Context.VisibleCell)
                    {
                        return MoveToward(Context.VisibleCell.position);
                    }
                    //Runs away from a visible guard
                    if (Context.VisibleGuard)
                    {
                        return MoveAway(Context.VisibleGuard.position);
                    }
                    return Wander();

                case AgentState.Guard:
                    //Chases after visible orcs/prisoners (I was far too lazy to change the tag in all the places it was referenced from Orc to Prisoner)
                    if(Context.VisibleOrc)
                    {
                        return MoveToward(Context.VisibleOrc.position);
                    }
                    return Wander();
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

        void OnTriggerEnter(Collider other)
        {
            //Allows only the jailbreaker to unlock cells
            if (agentState == AgentState.Jailbreaker)
            {
                if (other.CompareTag("CellDoor"))
                {
                    other.gameObject.SetActive(false);
                }
            }
        }
        private void OnCollisionEnter(Collision collision)
        {
            //Allows the guards to capture prisoners, also have inCell here due to collision bugs so that if a prisoner gets to the inCell state and doesn't die they actually will
            if (agentState == AgentState.FreedPrisoner || agentState == AgentState.Jailbreaker || agentState == AgentState.InCell)
            {
                if (collision.gameObject.CompareTag("Guard"))
                {
                    MovementController.Respawn();
                }
            }
        }
    }
}
