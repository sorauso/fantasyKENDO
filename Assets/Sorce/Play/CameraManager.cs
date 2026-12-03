using UnityEngine;
//using static UnityEditor.PlayerSettings;

public class CameraManager : MonoBehaviour
{
    private Transform p1Transform;
    private Transform p2Transform;

    private Vector3 p1Pos;
    private Vector3 p2Pos;

    public void AddPlayer(FighterPlayer p1, FighterPlayer p2)
    {
        p1Transform = p1.transform;
        p2Transform = p2.transform;
        Debug.Log("SetPlayer");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        p1Pos = p1Transform.position;
        p2Pos = p2Transform.position;

        p1Pos.Set(p1Pos.x, 0.0f, p1Pos.z);
        p2Pos.Set(p2Pos.x, 0.0f, p2Pos.z);

        Vector3 distance = p2Pos - p1Pos;
        Vector3 cpos = p1Pos + (distance / 2);
        float lenght = distance.magnitude;

        lenght  = Mathf.Clamp(lenght, 6, 50);

        cpos.y = 1.85f;
        cpos.z = -8.93f * lenght * 0.1f;
        transform.position = cpos;
    }
}
