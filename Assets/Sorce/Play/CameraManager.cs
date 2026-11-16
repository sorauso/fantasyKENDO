using UnityEngine;
//using static UnityEditor.PlayerSettings;

public class CameraManager : MonoBehaviour
{
    [SerializeField] private FighterPlayer player1;
    [SerializeField] private FighterPlayer player2;

    public void AddPlayer(FighterPlayer p1, FighterPlayer p2)
    {
        player1 = p1;
        player2 = p2;
        Debug.Log("SetPlayer");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(player1 == null || player2 == null)
        {
            return;
        }

        Vector3 distance = player2.transform.position - player1.transform.position;
        Vector3 cpos = player1.transform.position + (distance / 2);
        float lenght = distance.magnitude;

        lenght  = Mathf.Clamp(lenght, 6, 50);

        cpos.y = 1.85f;
        cpos.z = -8.93f * lenght * 0.1f;
        transform.position = cpos;
    }
}
