using UnityEngine;
using TMPro;

public class PopupText : MonoBehaviour
{
    [SerializeField]
    private TextMeshPro _textObject;
    [SerializeField]
    private string _text;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            _textObject.text = _text;
            _textObject.gameObject.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            _textObject.gameObject.SetActive(false);
        }
    }
}
