using UnityEngine;

public class FallingObjectController : MonoBehaviour
{
    FallingObjectsInfo objectData;

    public void SetObjectData(FallingObjectsInfo data)
    {
        objectData = data;
        speed = objectData.objectSpeed;
    }


    /// <summary>
    /// the speed of the falling object based on a Vector 2
    /// </summary>
    [SerializeField] Vector2 speed;



    private void Update()
    {
        if (objectData == null)
        {
            Debug.LogError("Object data is not set for " + gameObject.name);
            return;
        }

        transform.Translate(speed * Time.deltaTime);
    }
    private void OnMouseDown()
    {
        Debug.Log("Clicked");
        destroyObject();
    }

    private void OnMouseEnter()
    {
        Debug.Log("Mouse entered");
    }

    void destroyObject()
    {
        //Destroy(gameObject);
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Trigger entered");

        destroyObject();
    }

}
