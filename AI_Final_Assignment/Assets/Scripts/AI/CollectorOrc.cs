using UnityEngine;
using UnityEngine.UIElements;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Controls the Collector Orc's pursuit and persistent search decisions.
    /// </summary>
    public sealed class CollectorOrc : OrcController
    {
        [SerializeField]
        private Transform[] swordSpawnLocations;

        [SerializeField]
        private float spawnArrivalDistance = 0.65f;

        [SerializeField] PlayerState playerState;

        private Transform currentSwordTarget;
        private CardinalDirection fleeDirection = CardinalDirection.None;
        public int index = 0;

        /// <summary>
        /// Evaluates the current context and chooses the Collector's movement direction.
        /// </summary>
        
        private void OnEnable()
        {
            //Chooses a new target as soon as the game loads
            ChooseNewSwordTarget();
        }
        public override CardinalDirection ChooseDirection()
        {
            // Rule 1:
            // Powered Player Visible -> Flee Using A Persistent Random Direction
            //

            // Choose a random movement direction once.
            // Continue using that direction while it remains available.
            // Do not choose a new random direction every frame.

            if (Context.VisiblePlayer == true && playerState.IsPowered) //Need to start by checking if the current direction is valid, then if it is pass the whole check state.
            {
                Debug.Log("AHHHHH I DONT KNOW WHAT TO DO");
                if (IsDirectionAvailable(fleeDirection))
                {
                    return fleeDirection;
                }
                return fleeDirection = GetRandomDirection();
            }
            // Rule 2:
            // Sword Visible -> Move Toward Sword
            else if (Context.VisibleSword == true)
            {
                currentSwordTarget = Context.VisibleSword.transform;
                Debug.Log("Snatching sword");
                return MoveToward(currentSwordTarget.position);
            }
            // Rule 3:
            // Player Visible -> Chase Player
            else if (Context.VisiblePlayer == true)
            {
                Debug.Log("Chasing player");
                return MoveToward(Context.VisiblePlayer.position);
            }

            // Rule 4:
            // Otherwise Search Known Sword Spawn Locations
            //
            // Remember the current spawn target.
            // Choose a different target after arriving.
            if(Context.VisibleSword == false)
            {
                // Debug.Log("Searching...");

                if (transform.position == swordSpawnLocations[index].position) 
                //This was way more simple than I was making it to get this to iterate properly.. I tried a good few different odd methods before literally just checking their exact positions.
                {
                    ChooseNewSwordTarget();
                }

                return MoveToward(swordSpawnLocations[index].position);
            }
            Debug.Log("Somehow I got there");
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

        /// <summary>
        /// Chooses a new sword spawn target that differs from the current target when possible.
        /// </summary>
        private void ChooseNewSwordTarget()
        {
            index++;
            if (index > 3)
            {
                index = 0;
            }
            Debug.Log($"Index: {index}");
            // Select from swordSpawnLocations.
            // Avoid selecting currentSwordTarget when another location is available.
        }
    }
}
