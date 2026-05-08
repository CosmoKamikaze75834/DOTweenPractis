using DG.Tweening;
using UnityEngine;

public class RotatedCube : MonoBehaviour
{
    [SerializeField] private Vector3 _rotation;
    [SerializeField] private float _duration;

    private int _cycle = -1;

    private void Start()
    {
        transform.DORotate(_rotation, _duration).SetLoops(_cycle, LoopType.Yoyo);
    }
}