using UnityEngine;

public class TowerManager : MonoBehaviour
{
    public GameObject regularTowerPrefab;
    public GameObject fastTowerPrefab;
    public GameObject heavyTowerPrefab;

    public Transform[] towerSpots; // predefined tower positions in scene

    private int currentSpotIndex = 0;

    public void PlaceRegularTower()
    {
        if (currentSpotIndex < towerSpots.Length)
            Instantiate(regularTowerPrefab, towerSpots[currentSpotIndex++].position, Quaternion.identity);
    }

    public void PlaceFastTower()
    {
        if (currentSpotIndex < towerSpots.Length)
            Instantiate(fastTowerPrefab, towerSpots[currentSpotIndex++].position, Quaternion.identity);
    }

    public void PlaceHeavyTower()
    {
        if (currentSpotIndex < towerSpots.Length)
            Instantiate(heavyTowerPrefab, towerSpots[currentSpotIndex++].position, Quaternion.identity);
    }
}
