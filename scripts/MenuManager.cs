using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject defaultCanvas;
    public GameObject vehicleSelector;
    public GameObject mapSelector;

    // Call this when the "Start" button on Default Canvas is clicked
    public void OpenVehicleSelector()
    {
        defaultCanvas.SetActive(false);
        vehicleSelector.SetActive(true);
    }

    // Call this when a vehicle is picked
    public void OpenMapSelector()
    {
        vehicleSelector.SetActive(false);
        mapSelector.SetActive(true);
    }
}