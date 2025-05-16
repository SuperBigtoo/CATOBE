using Assets.Scripts.PathFinding;
using System.Collections.Generic;
using UnityEngine;

public class Slime : MonoBehaviour
{
    public BoxCollider2D slimeCollider;
    public Rigidbody2D slimeRigidbody;
    public Animator slimeAnimator;

    public int panicMultiplier = 1;
    public float movingSpeed = 2f;
    public Vector2 velocity;
    public bool isMoving;

    public Node curNode;
    public List<Node> curPath = new();
    public List<Node> prevPath = new();
    public AStar aStarPathFinding;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        aStarPathFinding = gameObject.AddComponent<AStar>();
        curNode = NodeGenerator.Instance.GetCurrentNode(slimeCollider.bounds.center);
    }

    // Update is called once per frame
    void Update()
    {
        //Create a new path if the current path is empty
        if (curPath.Count == 0)
        {
            aStarPathFinding.ClearReserveredPath(gameObject.GetInstanceID());

            curPath = aStarPathFinding.GeneratePath(
                gameObject.GetInstanceID(),
                curNode,
                aStarPathFinding.AllNodes()[Random.Range(0, aStarPathFinding.AllNodes().Length)]);
        }
    }

    void FixedUpdate()
    {
        Movement();
    }

    void Movement()
    {
        if (curPath.Count > 0)
        {
            int x = 0;
            slimeRigidbody.MovePosition(
                Vector2.MoveTowards(
                    transform.position,
                    new Vector2(curPath[x].transform.position.x, curPath[x].transform.position.y),
                    (movingSpeed * panicMultiplier) * Time.fixedDeltaTime));

            if (Vector2.Distance(slimeRigidbody.position, curPath[x].transform.position) < 0.1f)
            {
                curNode = curPath[x];
                curPath.RemoveAt(x);
            }
        }      
    }
}
