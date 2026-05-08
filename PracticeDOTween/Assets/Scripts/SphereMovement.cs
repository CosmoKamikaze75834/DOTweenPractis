using DG.Tweening;
using UnityEngine;

public class SphereMovement : MonoBehaviour
{
    [SerializeField] private float _position;
    [SerializeField] private float _duration;

    private int _cycle = -1;

    private void Start()
    {
        transform.DOMoveX(_position, _duration).SetLoops(_cycle, LoopType.Yoyo);
    }
}