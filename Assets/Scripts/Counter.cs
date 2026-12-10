using TMPro;
using UnityEngine;

public class Counter : MonoBehaviour
{
    private int _count;
    private TextMeshProUGUI _pro;

    void Start()
    {
        _pro = GetComponent<TextMeshProUGUI>();
        _pro.text = _count.ToString();
    }

    internal void Plus(int i)
    {
        _count += i;
        _pro.text = _count.ToString();
    }
}