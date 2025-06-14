using Assets.Scripts.PathFinding.ObjectPathFinding;
using UnityEngine;

namespace Assets.Scripts.Player
{
    public class PlayerEntity : MonoBehaviour
    {
        public BoxCollider2D myCollider;
        public Rigidbody2D myRigidbody;
        public Animator myAnimator;

        // This variable is used to set the speed of the player
        public float movingSpeed = 2.64f;
        public Vector2 velocity;
        public bool isMoving;

        public Node curNode;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start() { }

        // Update is called once per frame
        void Update()
        {
            ProcessInputs();
        }

        // FixedUpdate is called every fixed framerate frame, if the MonoBehaviour is enabled
        void FixedUpdate()
        {
            Movement();
        }

        // This method processes player inputs and updates the velocity vector
        void ProcessInputs()
        {
            // Get input from WASD or arrow keys
            float moveX = Input.GetAxisRaw("Horizontal");
            float moveY = Input.GetAxisRaw("Vertical");

            // Normalize movement vector to prevent faster diagonal movement
            velocity = new Vector2(moveX, moveY).normalized;

            // Update animation parameters
            isMoving = velocity.magnitude > 0;

            // Set Animator parameters
            myAnimator.SetBool("isMoving", isMoving);
            myAnimator.SetBool("isMovingUp", isMoving && velocity.y > 0);
            myAnimator.SetBool("isMovingDown", isMoving && velocity.y < 0);
        }

        // This method handles player movement and animation
        void Movement()
        {
            // Update the player's linear velocity instead of the obsolete velocity property
            myRigidbody.linearVelocity = new Vector2(velocity.x, velocity.y) * movingSpeed;

            // Update the player's position based on the Rigidbody2D's position
            curNode = PathFindingManager.GetCurrentNode(myCollider.bounds.center);
        }

        // This method is called when the collider attached to this GameObject collides with another collider
        void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Wall"))
            {
                Debug.Log("Player collided with Entity!");

                // Calculate direction away from wall
                Vector2 pushDirection = collision.contacts[0].normal;

                // Apply a subtle manual pushback
                myRigidbody.position += pushDirection * 0.05f; // Tweak 0.05f for feel
            }
        }
    }
}
