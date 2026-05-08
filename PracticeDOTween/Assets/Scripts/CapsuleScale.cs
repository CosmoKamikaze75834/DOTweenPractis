using DG.Tweening;
using UnityEngine;

public class CapsuleScale : MonoBehaviour
{
    [SerializeField] private float _scale;
    [SerializeField] private float _duration;

    private int _cycle = -1;

    private void Start()
    {
        transform.DOScale(_scale, 5).SetLoops(_cycle, LoopType.Yoyo);
    }
}