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
        public bool wasFreed = false;

        /// <summary>
        /// Evaluates the current context and chooses the Hunter's movement direction.
        /// </summary>
        public override CardinalDirection ChooseDirection()
        {
            switch (agentState)
            {
                case AgentState.InCell:
                    if(!Context.VisibleCell)
                    {
                        agentState = AgentState.FreedPrisoner;
                        wasFreed = true;
                        break;
                    }
                    return CardinalDirection.None;

                case AgentState.FreedPrisoner:
                    wasFreed = true;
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
                    wasFreed = true;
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
        private void ChooseNewCellTarget()
        {
            index++;
            if (index > 11)
            {
                index = 0;
            }
            Debug.Log($"Index: {index}");
            // Selects from the list of locked cells.
        }

        void OnTriggerEnter(Collider other)
        {
            if (agentState == AgentState.Jailbreaker)
            {
                if (other.CompareTag("CellDoor"))
                {
                    other.gameObject.SetActive(false);
                }
            }
        }
        private IEnumerator FreedWait()
        {
            yield return new WaitForSeconds(1);
            if (wasFreed == false)
                AgentCell.SetActive(false);
        }
    }
}
