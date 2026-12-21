using UnityEngine;

public class SetRank : MonoBehaviour
{
    private void Start()
    {
        RankingManager.Instance.Load();
    }
}
