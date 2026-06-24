using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(LineRenderer))]
public class PlayersMainScript : MonoBehaviour
{
    LineRenderer line;
    
    void Awake()
    {
        line = GetComponent<LineRenderer>();
    }
    
    void OnMouseDown()
    {
        Debug.Log(gameObject.name + " was clicked");
        GameObject.Find("BattleController").GetComponent<BattleAdmin>().playerSelected = gameObject;
    }

    void OnMouseDrag()
    {
        Debug.Log(gameObject.name + " is being dragged");
        // Draw a line from the player to the mouse position
        line.SetPosition(0, transform.position); // Depois colocar um offset para a linha não ficar no meio do player e smi no pe
        line.SetPosition(1, Camera.main.ScreenToWorldPoint(Input.mousePosition));
        // Nao deixar a linha grossa, para isso vamos usar o LineRenderer e setar a largura da linha
        line.startWidth = 0.1f;
        line.startColor = Color.white;
        line.endWidth = 0.1f;
        line.endColor = Color.white;
    }

    void OnMouseUp()
    {
        Debug.Log(gameObject.name + " was released");
        GameObject.Find("BattleController").GetComponent<BattleAdmin>().playerSelected = null;
        // Destroi a linha quando o mouse é solto
        line.SetPosition(0, Vector3.zero);
        line.SetPosition(1, Vector3.zero);
        // Resetar a largura da linha
        line.startWidth = 0f;
        line.endWidth = 0f;
        // Resetar a cor da linha
        line.startColor = Color.clear;
        line.endColor = Color.clear;
    }

    void OnMouseOver()
    {
        if (gameObject.CompareTag("Enemy"))
        {
            Debug.Log(gameObject.name + " is being hovered over");
            // Alterar a cor da linha para vermelha
            // Aplicar este codigo no script do inimigo, para que a linha fique vermelha quando o mouse estiver sobre o inimigo
        }
    }
}
