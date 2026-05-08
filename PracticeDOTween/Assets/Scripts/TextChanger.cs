using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TextChanger : MonoBehaviour
{
    [SerializeField] private Text _text;
    [SerializeField] private float _duration;

    private void Start()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(_text.DOText("Я заменил этот текст", _duration));
        sequence.Append(_text.DOText(" Я добавил этот текст", _duration).SetRelative());
        sequence.Append(_text.DOText("Я взломал этот текст", _duration, true, ScrambleMode.All));
    }
}