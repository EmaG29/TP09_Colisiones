using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractionArea : MonoBehaviour
{
    public scoreUIManager scoreUIMgr;
    // Start is called before the first frame update
    void OnCollisionEnter(Collision col){
        
        if (col.gameObject.CompareTag("pickable")){
            Debug.Log("Hubo colisión con un pickable");
            Destroy(col.gameObject);
            scoreUIMgr.AddPointAndUpdateScoreUI();

        }

    }
}
