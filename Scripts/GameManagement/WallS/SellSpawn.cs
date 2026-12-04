using UnityEngine;

public class SellSpawn : MonoBehaviour
{
    [SerializeField]private Transform[] sellPlatform;
    [SerializeField]private Transform[] pos;



    void Start()
    {
        UpdateSellPlatform();
    }

    public void UpdateSellPlatform()
    {
        for (int i = 0; i < pos.Length; i++)
        {
            sellPlatform[i].position = pos[i].position;
        }
    }
}
