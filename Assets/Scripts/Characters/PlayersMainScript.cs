using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(LineRenderer))]
public class PlayersMainScript : MonoBehaviour
{
    private LineRenderer line;
    private BattleAdmin battleAdmin;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        battleAdmin = GameObject.Find("BattleController").GetComponent<BattleAdmin>();

        // Deixa a linha invisível no início
        ClearLine();
    }

    void OnMouseDown()
    {
        Debug.Log($"{gameObject.name} was clicked");
        battleAdmin.playerSelected = gameObject;
    }

    void OnMouseDrag()
    {
        Debug.Log($"{gameObject.name} is being dragged");

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = transform.position.z; // Corrige o eixo Z

        line.positionCount = 2;

        line.SetPosition(0, transform.position);
        line.SetPosition(1, mousePosition);

        line.startWidth = 0.1f;
        line.endWidth = 0.1f;

        line.startColor = Color.white;
        line.endColor = Color.white;
    }

    void OnMouseUp()
    {
        Debug.Log($"{gameObject.name} was released");

        Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);

        if (hit.collider != null)
        {
            // Soltou sobre um Player
            if (hit.collider.TryGetComponent(out PlayersMainScript player))
            {
                OnPlayerReleased(player);
            }
            // Soltou sobre um Enemy
            else if (hit.collider.TryGetComponent(out EnemyMainScript enemy))
            {
                OnEnemyReleased(enemy);
            }
            else
            {
                Debug.Log("Soltou em outro objeto: " + hit.collider.name);
            }
        }
        else
        {
            Debug.Log("Soltou no vazio.");
        }

        battleAdmin.playerSelected = null;

        ClearLine();
    }

    private void OnPlayerReleased(PlayersMainScript player)
    {
        Debug.Log($"Função de PLAYER executada -> {player.name}");

        // TODO:
        // Aplicar cura, buff ou interação entre aliados.
    }

    private void OnEnemyReleased(EnemyMainScript enemy)
    {
        Debug.Log($"Função de ENEMY executada -> {enemy.name}");

        // TODO:
        // Aplicar ataque ou habilidade.
    }

    private void ClearLine()
    {
        line.positionCount = 2;
        line.SetPosition(0, Vector3.zero);
        line.SetPosition(1, Vector3.zero);

        line.startWidth = 0f;
        line.endWidth = 0f;

        line.startColor = Color.clear;
        line.endColor = Color.clear;
    }
}