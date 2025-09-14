using System.Collections.Generic;
using UnityEngine;

public class SceneObjectLoader : MonoBehaviour
{
    List<GameObject> list = new List<GameObject>();
    public GameObject CO;
    public Transform panel;
    int i;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        Invoke("AllObjects",5);
    }

    // Update is called once per frame
    void Update()
    {
       

    }
    public void AllObjects()
    {

        foreach (GameObject item in list)
        {
            if (item != null) item.AddComponent<DELETE>();
        }
        list.Clear();
        Transform[] charactors = FindObjectsByType<Transform>(sortmode.main);
        foreach (Transform file in charactors)
        {
            list.Add(Instantiate(CO, panel));
            list[list.Count - 1].GetComponent<ObjectDelete>().Object2 = file.gameObject;
            list[list.Count - 1].GetComponent<ObjectDelete>().objname.text = file.gameObject.name;


        }

    }
   
}
