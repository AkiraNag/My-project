using UnityEngine;

// Cria vários pontos (cubos) em posições aleatórias ao iniciar a cena.
public class PointSpawner : MonoBehaviour
{
    public GameObject pointPrefab;                  // prefab do cubo a ser criado
    public int count = 5;                           // quantos pontos criar
    public Vector2 areaSize = new Vector2(8f, 8f);  // tamanho da área de spawn (X e Z)
    public float height = 0.5f;                     // altura em que os pontos aparecem

    void Start()
    {
        for (int i = 0; i < count; i++)
        {
            // Sorteia uma posição dentro da área, centrada na origem
            float x = Random.Range(-areaSize.x / 2f, areaSize.x / 2f);
            float z = Random.Range(-areaSize.y / 2f, areaSize.y / 2f);
            Vector3 position = new Vector3(x, height, z);

            // Cria uma cópia do prefab na cena
            Instantiate(pointPrefab, position, Quaternion.identity);
        }
    }
}
