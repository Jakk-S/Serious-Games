using System.Collections;
using UnityEngine;

public class GateController : MonoBehaviour
{
    public bool Opening { get; private set; } = false;

    private bool rotating = false;

    private void FixedUpdate()
    {
        if (rotating && Opening)
            transform.Rotate(0, 0, 5);
    }

    public void OpenGate()
    {
        Opening = true;
        StartCoroutine(OpenGate(5f));
    }

    private IEnumerator OpenGate(float duration)
    {
        float elapsedTime = 0;
        while (Opening)
        {
            transform.position = new Vector2(transform.position.x, transform.position.y + Time.deltaTime);
            yield return null;
        }
    }

    public void RotateGate()
    {
        Opening = true;
        rotating = true;
    }

    public void FixGate()
    {
        Opening = false;
        transform.position = new Vector2(3, 2);
    }

    public void FixRotate()
    {
        Opening = false;
        rotating = false;
        transform.rotation = Quaternion.Euler(0, 0, 135);
    }

    public void BreakGate()
    {
        Destroy(transform.parent.gameObject);
    }

    public void BecomeVis()
    {
        transform.parent.gameObject.SetActive(true);
    }
}
