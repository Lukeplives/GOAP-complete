using System;
using System.Collections.Generic;
using UnityEngine;

public class PlacementSystem : MonoBehaviour
{
    private InputManager inputManager;
    [SerializeField] Grid grid;

    [SerializeField] private ObjectsDatabaseSO database;
    private ObjectPlacer objectPlacer;


    [SerializeField] private GameObject[] gridVisualization;

    private GridData floorData, furnitureData;

    private PreviewSystem preview;
    private Vector3Int lastDetectedPosition = Vector3Int.zero;

    IPlacementState placementState;

    private void Start()
    {
        inputManager = FindFirstObjectByType<InputManager>();
        preview = FindFirstObjectByType<PreviewSystem>();
        objectPlacer = FindFirstObjectByType<ObjectPlacer>();
        floorData = new GridData();
        furnitureData = new();


        StopPlacement();
    }

    private void Update()
    {
        if(placementState == null)
            return;

        Vector3 mousePosition = inputManager.GetSelectedMapPosition();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);

        if(lastDetectedPosition != gridPosition)
        {
            placementState.UpdateState(gridPosition);
            lastDetectedPosition = gridPosition;
            
        }
    }

    public void StartPlacement(int ID)
    {
        StopPlacement();
        //gridVisualization.SetActive(true);
        foreach(GameObject gridVis in gridVisualization)
        {
            gridVis.SetActive(true);
        }
        placementState = new PlacementState(ID, grid, preview, database, floorData, furnitureData, objectPlacer);
        inputManager.OnClicked += PlaceStructure;
        inputManager.OnExit += StopPlacement;
    }

    private void StopPlacement()
    {
        if(placementState != null)
        {
            //gridVisualization.SetActive(false);
            foreach(GameObject gridVis in gridVisualization)
            {
                gridVis.SetActive(false);
            }
            placementState.EndState();
            inputManager.OnClicked -= PlaceStructure;
            inputManager.OnExit -= StopPlacement; 
            lastDetectedPosition = Vector3Int.zero;
            placementState = null;   
        }
    }

    public void StartRemoving()
    {
        StopPlacement();
        //gridVisualization.SetActive(true);
        foreach(GameObject gridVis in gridVisualization)
        {
            gridVis.SetActive(true);
        }
        placementState = new RemovingState(grid, preview, floorData, furnitureData, objectPlacer);
        inputManager.OnClicked += PlaceStructure;
        inputManager.OnExit += StopPlacement;
    }

    private void PlaceStructure()
    {
        if (inputManager.IsPointerOverUI())
            return;
        Vector3 mousePosition = inputManager.GetSelectedMapPosition();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);

        placementState.OnAction(gridPosition);

    }

    // private bool CheckPlacementValidity(Vector3Int gridPosition, int selectedObjectIndex)
    // {
    //     GridData selectedData = database.objectsData[selectedObjectIndex].ID == 0 ? floorData : furnitureData;
    //     return selectedData.CanPlaceObjectAt(gridPosition, database.objectsData[selectedObjectIndex].Size);
    // }
}
