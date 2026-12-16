using UnityEngine;

public class Bolt : MonoBehaviour
{
    public float Timer = 3.0f;
    float time = 0;
    void FixedUpdate()
    {
        time += Time.deltaTime;
        gameObject.transform.position = transform.position + new Vector3(0.5f,0,0);
        if (time > Timer)
        {
            Destroy(gameObject);
        }
    }

    //private void OnCollisionEnter(Collision collision)
    //{
    //    Debug.Log("bolt hit something");
    //    if (collision.gameObject.CompareTag("Player"))
    //    {
    //        return;
    //    }

    //    else
    //    {
    //        Destroy(gameObject);
    //    }
    //}
}
