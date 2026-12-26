using UnityEngine;

public class FallingObjectController : MonoBehaviour
{
    FallingObjectsInfo objectData;
    /// <summary>
    /// To send score information 
    /// </summary>
    /// <param name="iScore">The score to be send</param>
    public delegate void ObjectClicked(int iScore);
    /// <summary>
    /// Triggers when an object is clicked by player
    /// </summary>
    public static event ObjectClicked OnObjectClicked;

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
            //Debug.LogError("Object data is not set for " + gameObject.name);
            return;
        }

        transform.Translate(speed * Time.deltaTime);
    }
    private void OnMouseDown()
    {
        //Debug.Log("Clicked");
        OnObjectClicked?.Invoke(objectData.objectScore);
        destroyObject();
    }

   

    void destroyObject()
    {
        //Destroy(gameObject);
        
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Debug.Log("Trigger entered");
        
        destroyObject();
    }

}
