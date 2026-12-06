using UnityEngine;

public interface IPlacementState
{
    void EndState();
    void OnAction(Vector3Int gridPosition);
    void UpdateState(Vector3Int gridPosition);
}

public class PlacementState : IPlacementState
{
    private int selectedObjectIndex = -1;
    int ID;
    Grid grid;
    PreviewSystem previewSystem;
    ObjectsDatabaseSO database;
    GridData floorData;
    GridData furnitureData;
    ObjectPlacer objectPlacer;
    private BoxCollider[] gridBounds;

    public PlacementState(int iD, Grid grid, PreviewSystem previewSystem, ObjectsDatabaseSO database, GridData floorData, GridData furnitureData, ObjectPlacer objectPlacer, BoxCollider[] gridBounds)
    {
        ID = iD;
        this.grid = grid;
        this.previewSystem = previewSystem;
        this.database = database;
        this.floorData = floorData;
        this.furnitureData = furnitureData;
        this.objectPlacer = objectPlacer;
        this.gridBounds = gridBounds;

        selectedObjectIndex = database.objectsData.FindIndex(data => data.ID == ID);
        if (selectedObjectIndex > -1)
        {
            previewSystem.StartShowingPlacementPreview(database.objectsData[selectedObjectIndex].Prefab, database.objectsData[selectedObjectIndex].Size);
        }
        else
        {
            throw new System.Exception($"No object with ID {iD}");
        }
    }

    public void EndState()
    {
        previewSystem.StopShowingPreview();
    }

    public void OnAction(Vector3Int gridPosition)
    {
        bool placementValidity = CheckPlacementValidity(gridPosition, selectedObjectIndex);

        if (placementValidity == false)
            return;

        int preco = database.objectsData[selectedObjectIndex].Preco;

        if (!TurnManager.Instancia.TentarGastarDinheiro(preco))
        {
            Debug.Log("Dinheiro insuficiente para posicionar este objeto!");
            return;
        }

        Vector3 cellCenter = grid.GetCellCenterWorld(gridPosition);

        int index = objectPlacer.PlaceObject(
            database.objectsData[selectedObjectIndex].Prefab,
            new Vector3(cellCenter.x, 0, cellCenter.z)
        );

        GridData selectedData = database.objectsData[selectedObjectIndex].ID == 0
            ? floorData
            : furnitureData;

        selectedData.AddObjectAt(
            gridPosition,
            database.objectsData[selectedObjectIndex].Size,
            database.objectsData[selectedObjectIndex].ID,
            index
        );

        Vector3 cursorPosition = grid.CellToWorld(gridPosition);

        previewSystem.UpdatePosition(cellCenter, cursorPosition, false);
    }

    private bool CheckPlacementValidity(Vector3Int gridPosition, int selectedObjectIndex)
    {
        GridData selectedData =
            database.objectsData[selectedObjectIndex].ID == 0
            ? floorData
            : furnitureData;

        Vector2Int tamanho = database.objectsData[selectedObjectIndex].Size;

        // Primeiro verifica se está dentro dos limites da grid.
        if (!EstaDentroDaGrid(gridPosition, tamanho))
            return false;

        // Depois verifica se as células estão disponíveis.
        return selectedData.CanPlaceObjectAt(gridPosition, tamanho);
    }

    public void UpdateState(Vector3Int gridPosition)
    {
        bool placementValidity = CheckPlacementValidity(
            gridPosition,
            selectedObjectIndex
        );

        Vector3 cellCenter = grid.GetCellCenterWorld(gridPosition);

        Vector3 previewPosition = new Vector3(
            cellCenter.x,
            0,
            cellCenter.z
        );

        Vector3 cursorPosition = grid.CellToWorld(gridPosition);

        previewSystem.UpdatePosition(previewPosition, cursorPosition, placementValidity);
    }
        private bool EstaDentroDaGrid(Vector3Int posicao, Vector2Int tamanho)
    {
        // Canto inicial da construção.
        Vector3 cantoInferior = grid.CellToWorld(posicao);

        // Canto oposto, considerando X e Z.
        Vector3 cantoSuperior = grid.CellToWorld(
            posicao + new Vector3Int(tamanho.x, 0, tamanho.y)
        );

        Vector3[] cantos =
        {
            cantoInferior,
            new Vector3(cantoSuperior.x, cantoInferior.y, cantoInferior.z),
            new Vector3(cantoInferior.x, cantoInferior.y, cantoSuperior.z),
            new Vector3(cantoSuperior.x, cantoInferior.y, cantoSuperior.z)
        };

        foreach (BoxCollider collider in gridBounds)
        {
            if (collider == null)
                continue;

            Bounds limites = new Bounds(collider.center, collider.size);

            bool todosCantosDentro = true;

            foreach (Vector3 canto in cantos)
            {
                // Converte a posição mundial para o espaço local do collider.
                Vector3 pontoLocal = collider.transform.InverseTransformPoint(canto);

                // Ignora a altura e verifica somente X e Z.
                pontoLocal.y = collider.center.y;

                if (!limites.Contains(pontoLocal))
                {
                    todosCantosDentro = false;
                    break;
                }
            }

            if (todosCantosDentro)
                return true;
        }

        return false;
    }
}
