using DG.Tweening;
using UnityEngine;

public class TweenLearn : MonoBehaviour
{
    private void Start()
    {
        transform.DOMove(new Vector3(0, 0, 10), 3f);
    }
}