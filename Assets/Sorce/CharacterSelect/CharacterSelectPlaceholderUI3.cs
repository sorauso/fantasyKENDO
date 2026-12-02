using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.TextCore.Text;

public class CharacterSelectPlaceholderUI: MonoBehaviour
{
    [SerializeField] private GameObject[] Characters;
    private GameObject player01Character;
    private GameObject player02Character;
    private PlayerController player01;
    private PlayerController player02;

    [SerializeField] private Vector3 player01CharacterPosition;
    [SerializeField] private Vector3 player02CharacterPosition;

    private void Update()
    {
        if(player01 == null)
        {
            return;
        }
        if (player02 == null)
        {
            return;
        }

        if(player01.ismove)
        {
            if(player01.currentPlayerCharacter > Characters.Length)
            {
                return;
            }
            Destroy(player01Character);
            player01Character = null;
            player01Character = Instantiate(Characters[player01.currentPlayerCharacter], player01CharacterPosition,new Quaternion(0,180,0,0));
        }
        if (player02.ismove)
        {
            if (player02.currentPlayerCharacter > Characters.Length)
            {
                return;
            }
            Destroy(player02Character);
            player02Character = null;
            player02Character = Instantiate(Characters[player02.currentPlayerCharacter], player02CharacterPosition, new Quaternion(0, 0, 0, 0));
        }

        if(player01.isSelected && player02.isSelected)
        {
            SceneManager.Instance.SceneChenge("fantasyKENDO");
        }
    }

    public void SetContllore(PlayerController p1,PlayerController p2)
    {
        player01 = p1;
        player02 = p2;

        if (player01.currentPlayerCharacter > Characters.Length)
        {
            return;
        }
        player01Character = Instantiate(Characters[player01.currentPlayerCharacter], player01CharacterPosition, new Quaternion(0, 180, 0, 0));
        if (player02.currentPlayerCharacter > Characters.Length)
        {
            return;
        }
        player02Character = Instantiate(Characters[player02.currentPlayerCharacter], player02CharacterPosition, new Quaternion(0, 0, 0, 0));
    }
}