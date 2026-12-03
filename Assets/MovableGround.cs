using UnityEngine;

public class MovableGround : MonoBehaviour
{
    public Vector3 moveAxis;
    public float moveSpeed;
    public float moveDistance;
    public Vector3 origin;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        origin = transform.position;
    }
    private void OnDrawGizmos()
    {
        Vector3 maxPosition = transform.position + Mathf.Sin(Mathf.PI / 2) * moveDistance * moveAxis;
        Vector3 minPosition = transform.position + Mathf.Sin(3*Mathf.PI / 2) * moveDistance * moveAxis;
        Gizmos.DrawWireCube(maxPosition, new Vector3(6,1.5f,6));
        Gizmos.DrawWireCube(minPosition, new Vector3(6, 1.5f, 6));
    }
    // Update is called once per frame
    void Update()
    {
        transform.position = moveAxis*(Mathf.Sin(Time.time*moveSpeed) * moveDistance)+origin;
    }
}
