using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BreakableController : MonoBehaviour
{
    [SerializeField] List<Color> listColor;
    [SerializeField] private SpriteRenderer sr;


    private void Start()
    {
        var index = Random.Range(0, listColor.Count);
        var color = listColor[index];
        sr.color = color;
    }
}
