using DG.Tweening;
using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    [SerializeField] private MeshRenderer _meshRenderer;
    [SerializeField] private Color _color;
    [SerializeField] private float _duration;

    private int _cycle = -1;

    private void Start()
    {
        _meshRenderer.material.DOColor(_color, _duration).SetLoops(_cycle, LoopType.Yoyo);
    }
}