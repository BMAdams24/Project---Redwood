using TMPro;
using UnityEngine;

public class BuildManager : MonoBehaviour
{
    public GameObject campfirePrefab;
    public GameObject storageRackPrefab;

    //Currently selected blueprint
    private GameObject selectedBlueprint;

    private PlotManager plotManager;

    private bool buildMode = false;

    //Blueprint selection display
    public TextMeshProUGUI blueprintText;
    private string selectedBlueprintName;

    private void Start()
    {
        plotManager = FindAnyObjectByType<PlotManager>();

        //Default blueprint
        selectedBlueprint = campfirePrefab;
        UpdateBlueprintUI();
    }

    private void Update()
    {
        //Select campfire
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            selectedBlueprint = campfirePrefab;
            selectedBlueprintName = "Campfire";
            UpdateBlueprintUI();
            Debug.Log("Selected campfire blueprint");
        }

        //Select Storagerack
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            selectedBlueprint = storageRackPrefab;
            selectedBlueprintName = "Storage Rack";
            UpdateBlueprintUI();
            Debug.Log("Selected storagerack blueprint");
        }


        if (Input.GetKeyDown(KeyCode.B))
        {
            buildMode = !buildMode;

            Debug.Log(buildMode ? "Build Mode On" : "Build Mode Off");
        }

        if (!buildMode)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            TryPlaceBlueprint();
        }
    }

    private void TryPlaceBlueprint()
    {
        if (!plotManager.ownsPlot)
        {
            Debug.Log("You Do Not Own This Plot");
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        //Place the blueprint
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (!plotManager.ownsPlot)
            {
                Debug.Log("You Do Not Own This Plot");
                return;
            }

            if (!hit.collider.CompareTag("BuildPlot"))
            {
                Debug.Log("Must build inside your plot.");
                return;
            }

            Instantiate(selectedBlueprint, hit.point + new Vector3(0, 0.5f, 0), Quaternion.identity);
            buildMode = false;

            Debug.Log(selectedBlueprint.name + " Placed!");
        }
    }

    private void UpdateBlueprintUI()
    {
        blueprintText.text = "Selected Blueprint:\n" + selectedBlueprintName;
    }
}
