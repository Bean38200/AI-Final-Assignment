using UnityEngine;

namespace GMPR2010.Assignment2
{
    /// <summary>
    /// Controls the student-designed Custom Orc.
    /// </summary>
    public sealed class CustomOrc : OrcController
    {
        public Transform rememberedOrc;
        [SerializeField] PlayerState player;
        [SerializeField] Material bodyMaterial;
        private float nearBuddyRadius = 3f;
        public float R, G, B, A;
        public Color newColor;
        /// <summary>
        /// Evaluates the current context and chooses the Custom Orc's movement direction.
        /// </summary>
        
        private void OnEnable()
        {
            R = 0.866f;
            G = 0.8f;
            B = 0;
            A = 1;
            newColor = new Color(R, G, B, A);
        }
        public override CardinalDirection ChooseDirection()
        {
            // Requirements:
            // - Minimum 5 rules
            // - Minimum 3 contexts
            // - Minimum 1 avoidance rule
            // - Minimum 1 persistent behavior
            // - Minimum 1 powered-player response
            //
            // Document the completed rules in a rules table.

            //Does all the heart attack functionality
            HeartAttack();

            //Remembers an orc if found
            if(Context.VisibleOrc == true)
            {
                if(rememberedOrc == null)
                {
                    Debug.Log("I found you!!");
                    rememberedOrc = Context.VisibleOrc;
                }
            }

            //Runs away randomly from the powered player
            if(Context.VisiblePlayer == true && player.IsPowered)
            {
                Debug.Log("AHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHHH");
                G -= 0.15f;
                return GetRandomDirection();
            }

            //Run away from the human if you have no orc buddy
            if(Context.VisiblePlayer == true && rememberedOrc == null)
            {
                G -= 0.5f;
                Debug.Log("IM SO SCARED");
                return MoveAway(Context.VisiblePlayer.position);
            }

            //Run away from the human if you're too far from your buddy
            if (rememberedOrc != null)
            {
                if (Context.VisiblePlayer == true && Vector3.Distance(transform.position, rememberedOrc.position) >= nearBuddyRadius)
                {
                    G -= 0.3f;
                    return MoveAway(Context.VisiblePlayer.position);
                }
            }


            //Chase the player if you have an orc buddy and are close to them
            if (Context.VisiblePlayer == true && Vector3.Distance(transform.position, rememberedOrc.position) <= nearBuddyRadius)
            {
                Debug.Log("My buddy and I are going for you!");
                return MoveToward(Context.VisiblePlayer.position);
            }

            //follows a remembered orc if it isn't null
            if(rememberedOrc != null )
            {
                if( G <= 0.8f && Vector3.Distance(transform.position, rememberedOrc.position) <= nearBuddyRadius)
                {
                    Debug.Log("Ahh I'm feeling better");
                    G += 0.05f;
                }
                //Debug.Log("Following my favourite guy");
                return MoveToward(rememberedOrc.position);
            }
            
            //Searches for an orc buddy
            if(Context.VisibleOrc == false)
            {
                //Debug.Log("Searching for a buddy...");
                G -= 0.02f;
                return Wander();
            }
            return Wander();
        }

        private void HeartAttack()
        {
            newColor = new Color(R, G, B, A);
            bodyMaterial.color = newColor;
            if (G <= 0)
            {
                Debug.Log("AHH MY HEART AHHHH");
                MovementController.Respawn();
                G = 0.8f;
            }
        }
        //This resets the heart attack if the orc dies by the player or kills the player
        private void OnCollisionEnter(Collision collision)
        {
            if(collision.gameObject.CompareTag("Player"))
            {
                G = 0.8f;
            }
        }
    }
}
