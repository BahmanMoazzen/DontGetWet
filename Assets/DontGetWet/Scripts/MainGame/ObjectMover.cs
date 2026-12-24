using UnityEngine;

public class ObjectMover : MonoBehaviour
{
    FallingObjectsInfo objectData;

    public void SetObjectData(FallingObjectsInfo data)
    {
        objectData = data;
        speed = objectData.objectSpeed;
    }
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
        Destroy(gameObject);
    }

}
