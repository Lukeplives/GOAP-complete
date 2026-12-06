using System;
using System.Collections.Generic;
using UnityEngine;

public class PlacementSystem : MonoBehaviour
{
    private InputManager inputManager;
    [SerializeField] Grid grid;

    [SerializeField] private ObjectsDatabaseSO database;
    private ObjectPlacer objectPlacer;

    [SerializeField] private GameObject placementUI;
    [SerializeField] private GameObject[] gridVisualization;

    [Header("Tooltip de Preço")]
    [SerializeField] private GameObject painelPreco;
    [SerializeField] private TMPro.TMP_Text textoPreco;

    private BoxCollider[] gridBounds;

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

        gridBounds = new BoxCollider[gridVisualization.Length];
        for(int i =0; i < gridVisualization.Length; i++)
        {
            gridBounds[i] = gridVisualization[i].GetComponent<BoxCollider>();
        }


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
        placementState = new PlacementState(ID, grid, preview, database, floorData, furnitureData, objectPlacer, gridBounds);
        inputManager.OnClicked += PlaceStructure;
        inputManager.OnExit += StopPlacement;
    }

    public void StopPlacement()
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
    public void UiView(bool validity)
    {
        placementUI.SetActive(validity);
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
    public void MostrarPreco(int ID)
    {
        ObjectData objeto = database.objectsData.Find(data => data.ID == ID);

        if (objeto == null)
            return;

        textoPreco.text = $"{objeto.Name}\nPreço: {objeto.Preco} moedas";
        painelPreco.SetActive(true);
    }

    public void EsconderPreco()
    {
        painelPreco.SetActive(false);
    }


}
