using UnityEngine;
using UnityEngine.Playables;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Controls the Guardian Orc's chest-searching and guarding decisions.
    /// </summary>
    public sealed class GuardianOrc : OrcController
    {
        [SerializeField]
        private Transform homeCorner;

        [SerializeField]
        private float guardRadius = 4f;

        [SerializeField]
        private float patrolInnerRadius = 1.5f;

        [SerializeField] PlayerState playerState;

        public Transform rememberedChest;

        /// <summary>
        /// Evaluates the current context and chooses the Guardian's movement direction.
        /// </summary>
        public override CardinalDirection ChooseDirection()
        {
            // Remember the chest after it is detected.
            if(Context.VisibleChest == true)
            {
                if(rememberedChest == null)
                {
                    rememberedChest = Context.VisibleChest;
                }
            }

            // Rule 1:
            // Powered Player Visible -> Return Home Corner
            if (Context.VisiblePlayer == true && playerState.IsPowered)
            {
                // Debug.Log("AHHHHHHHHHHHH I'M GOING HOME");
                return MoveToward(homeCorner.position);
            }

            // Rule 2:
            // Before Chest Found -> Wander
            else if (rememberedChest == null)
            {
                return Wander();
            }

            // Rule 3:
            // Player Near Chest -> Move Toward Player
            else if(Context.VisiblePlayer == true && Vector3.Distance(playerState.transform.position, rememberedChest.position) <= guardRadius)
            {
                // Debug.Log("Player near! Guard guard guard!");
                return MoveToward(playerState.transform.position);
            }

            // Rule 4:
            // Sword Near Chest -> Move Toward Sword
            else if(Context.VisibleChest && Context.VisibleSword)
            {
                // Debug.Log("Sword near chest, goin for it");
                return MoveToward(Context.VisibleSword.position);
            }

            // Rule 5:
            // Too Far From Chest -> Return To Chest
            else if (Vector3.Distance(transform.position, rememberedChest.position) >= guardRadius)
            {
                // Debug.Log("Too far from the chest, returning");
                return MoveToward(rememberedChest.position);
            }

            // Rule 6:
            // Too Close To Chest -> Move Away From Chest
            else if(Vector3.Distance(transform.position, rememberedChest.position) <= patrolInnerRadius)
            {
                // Debug.Log("Too close to the chest, moving away!");
                return MoveAway(rememberedChest.position);
            }

            // Rule 7:
            // Within Guard Zone -> Wander
            else if (Vector3.Distance(transform.position, rememberedChest.position) <= guardRadius)
            {
                Debug.Log("Within my zone, wandering..");
                return Wander();
            }
                Debug.Log("Somehow I got here.");
                return Wander();
        }

        /// <summary>
        /// Allows reversal while returning home from a powered player.
        /// </summary>
        public override bool AllowReverse()
        {
            return PlayerState.Instance != null && PlayerState.Instance.IsPowered;
        }
    }
}
