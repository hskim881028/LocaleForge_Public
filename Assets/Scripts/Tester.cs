using UnityEngine;

public class Tester : MonoBehaviour
{
    [SerializeField] private CustomText _text;

    private void Awake()
    {
        _text.Set("lv", 4);
        _text.Set("exp", 222);
    }
}