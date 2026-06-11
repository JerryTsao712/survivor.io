using UnityEngine;

public class OrbAnimator : MonoBehaviour
{
    private Vector3 startPos;
    private float offset;
    private ExpOrb orb;

    void Awake()
    {
        startPos = transform.localPosition;
        offset = Random.Range(0f, Mathf.PI * 2f);
        orb = GetComponent<ExpOrb>();
    }

    void Update()
    {
        if (orb != null && orb.IsAttracted) return;
        float bob = Mathf.Sin(Time.time * 3f + offset) * 0.08f;
        transform.localPosition = startPos + new Vector3(0f, bob, 0f);
        transform.Rotate(0f, 0f, 120f * Time.deltaTime);
    }
}
